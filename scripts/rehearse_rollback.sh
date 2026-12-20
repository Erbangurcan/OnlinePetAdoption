#!/usr/bin/env bash
# Rehearses a failed deployment and a rollback with synthetic data.
# Usage: scripts/rehearse_rollback.sh <previous image> <current image>
#
# 1. Store data that uses the current format: an approval by staff and an
#    application closed with a reason. Back the data volume up.
# 2. Deploy the current image, then a deliberately broken one.
# 3. Roll back to the previous image on the same volume and check that it shows
#    the data, still refuses a second application for the adopted animal and
#    keeps the reviewer and the reason when it saves.
# 4. Restore the backup into a new volume and check the previous image reads it.
set -euo pipefail

previous=${1:?previous image required}
current=${2:?current image required}

base=http://127.0.0.1:8080
volume=adoption-rollback-data
restore_volume=adoption-rollback-restore
container=adoption-rollback
approved=11111111-1111-1111-1111-111111111111
closed=22222222-2222-2222-2222-222222222222
reason="Closed because this animal was adopted."
work=$(mktemp -d)

cleanup() {
  docker rm -f "$container" >/dev/null 2>&1 || true
  docker volume rm -f "$volume" "$restore_volume" >/dev/null 2>&1 || true
  # Cleanup must not change the result of the rehearsal.
  rm -rf "$work" || true
}
trap cleanup EXIT

start() { # volume image [docker run options...]
  local data=$1 image=$2
  shift 2
  docker run -d --name "$container" -v "$data:/app/App_Data" \
    -p 127.0.0.1:8080:8080 "$@" "$image" >/dev/null
}

stop() {
  docker rm -f "$container" >/dev/null
}

wait_healthy() {
  for _ in {1..30}; do
    if [ "$(curl -fsS --max-time 2 "$base/health" 2>/dev/null)" = "Healthy" ]; then
      return 0
    fi
    sleep 1
  done
  docker logs "$container" || true
  return 1
}

check_records() {
  curl -fsS "$base/applications/$approved" | grep -q "Approved"
  local receipt
  receipt=$(curl -fsS "$base/applications/$closed")
  grep -q "Closed" <<<"$receipt"
  grep -qF "$reason" <<<"$receipt"
}

submit() { # animal id -> HTTP status
  local jar="$work/cookies" form token
  form=$(curl -fsS -c "$jar" "$base/animals/3/apply")
  token=$(grep -oP 'name="__RequestVerificationToken"[^>]*value="\K[^"]+' <<<"$form")
  curl -sS -o /dev/null -w '%{http_code}' -b "$jar" \
    --data-urlencode "ApplicantId=rollback-test-$1" \
    --data-urlencode "__RequestVerificationToken=$token" \
    "$base/animals/$1/apply"
}

stored() { # volume -> applications.json
  docker run --rm -v "$1:/app/App_Data" --entrypoint cat "$previous" \
    /app/App_Data/applications.json
}

cat >"$work/applications.json" <<EOF
[
  {"AnimalId": 1, "ApplicantId": "rollback-approved", "Status": 1, "Id": "$approved",
   "History": [
     {"Status": 0, "Timestamp": "2026-12-20T09:00:00+00:00", "ReviewerId": null, "Reason": null},
     {"Status": 1, "Timestamp": "2026-12-20T10:00:00+00:00", "ReviewerId": "staff001", "Reason": null}]},
  {"AnimalId": 1, "ApplicantId": "rollback-closed", "Status": 3, "Id": "$closed",
   "History": [
     {"Status": 0, "Timestamp": "2026-12-20T09:30:00+00:00", "ReviewerId": null, "Reason": null},
     {"Status": 3, "Timestamp": "2026-12-20T10:00:00+00:00", "ReviewerId": "staff001", "Reason": "$reason"}]}
]
EOF

echo "Previous image: $previous"
echo "Current image: $current"

docker volume create "$volume" >/dev/null
docker run --rm -i -v "$volume:/app/App_Data" --entrypoint sh "$previous" \
  -c 'cat > /app/App_Data/applications.json' <"$work/applications.json"

mkdir "$work/backup"
# Copy as root, then hand the backup to the user running this script.
# cp -a also copies the volume's owner onto the backup folder itself.
docker run --rm --user root -v "$volume:/from:ro" -v "$work/backup:/to" \
  --entrypoint sh "$previous" -c "cp -a /from/. /to/ && chown -R $(id -u):$(id -g) /to"
echo "Data backed up before deployment."

start "$volume" "$current"
wait_healthy
check_records
echo "Current version deployed and reads the stored data."
stop

start "$volume" "$current" -e ASPNETCORE_URLS=http://+:9090
if curl -fsS --retry 3 --retry-connrefused --retry-delay 1 "$base/health"; then
  echo "Expected deployment failure did not occur."
  exit 1
fi
echo "Deployment failure detected."
stop

start "$volume" "$previous"
wait_healthy
check_records
echo "Rolled back to the previous version. Stored data is shown."

status=$(submit 1)
[ "$status" = "409" ] || { echo "Second application for the adopted animal returned $status, expected 409."; exit 1; }
status=$(submit 3)
[ "$status" = "302" ] || { echo "New application returned $status, expected 302."; exit 1; }
echo "Previous version still refuses the adopted animal and saves new applications."
stop

stored "$volume" | python3 -c '
import json, sys
apps = {a["Id"]: a for a in json.load(sys.stdin)}
assert len(apps) == 3, f"expected 3 applications, found {len(apps)}"
closed = apps[sys.argv[1]]["History"][-1]
approved = apps[sys.argv[2]]["History"][-1]
assert closed["Reason"] == sys.argv[3], closed
assert closed["ReviewerId"] == "staff001", closed
assert approved["ReviewerId"] == "staff001", approved
' "$closed" "$approved" "$reason"
echo "Reviewer and closure reason kept after the previous version saved."

docker volume create "$restore_volume" >/dev/null
docker run --rm --user root -v "$restore_volume:/app/App_Data" -v "$work/backup:/from:ro" \
  --entrypoint sh "$previous" -c 'cp -a /from/. /app/App_Data/ && chown -R app:app /app/App_Data'
start "$restore_volume" "$previous"
wait_healthy
check_records
stop
[ "$(stored "$restore_volume" | python3 -c 'import json,sys; print(len(json.load(sys.stdin)))')" = "2" ]
echo "Backup restored into a new volume and read by the previous version."

echo "Rollback rehearsal passed."

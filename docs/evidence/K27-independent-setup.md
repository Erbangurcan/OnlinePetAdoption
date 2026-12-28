# K-27 - Independent Package Setup Evidence

| Item | Record |
|---|---|
| Performed by | Erban Gürcan (not the release author) |
| Dates | 27 December 2026. Newer-format refusal repeated on 28 December 2026 |
| Environment | Windows with WSL 2, Docker Engine 29.10.2. Docker was installed for this attempt |
| Release | `v1.0.0`, revision `c04b65e98dd35519fd4125c8878afa699e842d52`, CI [run 52120563195](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/52120563195) |
| Guide | [Release.md](../Release.md), section 5 |
| Source | Erban's report on PR #70: [comment](https://github.com/Erbangurcan/OnlinePetAdoption/pull/70#issuecomment-8147763648). Recorded by Anıl Güler with AI assistance (Claude) |

## Terminal output for 5.5 (28 December)

Copied from the report. The container was named `k27-proof-newer`.

```text
docker inspect --format '{{.State.ExitCode}}' k27-proof-newer
139

docker logs k27-proof-newer
Unhandled exception. OnlinePetAdoption.Web.Adoptions.IncompatibleDataFormatException: The stored data uses format 7, but this release reads format 6 or older. Start a release that reads this format, or restore the backup made before it was deployed.

docker run --rm -v k27-proof-newer:/d:ro --entrypoint cat $image /d/data-format.txt
7

docker image inspect $image --format '{{.Id}}'
sha256:6faa9cdacea09be41c63e98c095f4614b5bf445baf3917d400c6fd40cda21c72
```

Other results were reported as observations, without retained output. They
are listed in [Release.md](../Release.md), section 5.9.

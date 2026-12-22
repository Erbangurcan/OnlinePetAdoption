# K-15 process restart check (NFR-03), Windows PowerShell 5.1 or later.
# Starts the published app, seeds synthetic data, then stops and starts it ten
# times on the same data folder and compares the stored file, the receipts and
# the staff page with the state saved before the first restart.
#
#   dotnet publish src/OnlinePetAdoption.Web --configuration Release -o <root>\app
#   powershell -ExecutionPolicy Bypass -File scripts\restart_check.ps1 -Root <root>
#
# <root> must not contain a data folder yet. Port 5097 must be free.
# The staff access code below is a throwaway value for this check only.
param([Parameter(Mandatory = $true)][string]$Root)
$ErrorActionPreference = 'Stop'
$exe = Join-Path $Root 'app\OnlinePetAdoption.Web.exe'
$data = Join-Path $Root 'data'
$store = Join-Path $data 'applications.json'
$base = 'http://127.0.0.1:5097'
if (Test-Path $data) { throw 'data folder already exists' }
New-Item -ItemType Directory $data | Out-Null

$env:ASPNETCORE_URLS = $base
$env:Adoptions__StoragePath = $store
${env:Staff__Accounts__staff-k15} = 'k15-throwaway-code'
$env:Logging__LogLevel__Default = 'Warning'
$script:proc = $null

function Start-App {
    $script:proc = Start-Process $exe -WorkingDirectory (Split-Path $exe) -PassThru -WindowStyle Hidden
    $clock = [Diagnostics.Stopwatch]::StartNew()
    while ($clock.Elapsed.TotalSeconds -lt 30) {
        try {
            if ((Invoke-WebRequest "$base/health" -UseBasicParsing -TimeoutSec 2).Content -eq 'Healthy') {
                return [int]$clock.Elapsed.TotalMilliseconds
            }
        } catch { Start-Sleep -Milliseconds 100 }
    }
    throw 'app did not become healthy'
}

function Stop-App {
    Stop-Process -Id $script:proc.Id -Confirm:$false
    $script:proc.WaitForExit()
}

function Get-Token($html) {
    [regex]::Match($html, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"').Groups[1].Value
}

Add-Type -AssemblyName System.Net.Http
function New-Session {
    $handler = New-Object System.Net.Http.HttpClientHandler
    $handler.AllowAutoRedirect = $false
    $handler.CookieContainer = New-Object System.Net.CookieContainer
    $client = New-Object System.Net.Http.HttpClient($handler)
    $client.BaseAddress = [Uri]$base
    $client
}

function Get-Text($session, $path) {
    $response = $session.GetAsync($path).GetAwaiter().GetResult()
    if (-not $response.IsSuccessStatusCode) { throw "GET $path returned $([int]$response.StatusCode)" }
    $response.Content.ReadAsStringAsync().GetAwaiter().GetResult()
}

function Send-Form($session, $formPath, $path, $fields) {
    $fields['__RequestVerificationToken'] = [Net.WebUtility]::HtmlDecode((Get-Token (Get-Text $session $formPath)))
    $pairs = New-Object 'System.Collections.Generic.List[System.Collections.Generic.KeyValuePair[string,string]]'
    foreach ($key in $fields.Keys) { $pairs.Add((New-Object 'System.Collections.Generic.KeyValuePair[string,string]' $key, $fields[$key])) }
    $content = [System.Net.Http.FormUrlEncodedContent]::new($pairs)
    $response = $session.PostAsync($path, $content).GetAwaiter().GetResult()
    $location = if ($response.Headers.Location) { $response.Headers.Location.OriginalString } else { $null }
    [pscustomobject]@{ Code = [int]$response.StatusCode; Location = $location }
}

function Get-Hash([string]$text) {
    $bytes = [Text.Encoding]::UTF8.GetBytes($text)
    -join ([Security.Cryptography.SHA256]::Create().ComputeHash($bytes) | ForEach-Object { $_.ToString('x2') })
}

function Get-Snapshot($receipts) {
    $session = New-Session
    $receiptText = ($receipts | ForEach-Object {
        Get-Text $session $_ }) -join "`n"
    $signIn = Send-Form $session '/staff/signin' '/staff/signin' @{ StaffId = 'staff-k15'; AccessCode = 'k15-throwaway-code' }
    if ($signIn.Code -ne 302) { throw 'staff sign-in failed' }
    $staff = Get-Text $session '/staff'
    $staff = [regex]::Replace($staff, '(name="__RequestVerificationToken"[^>]*value=")[^"]+', '$1')
    [pscustomobject]@{
        File = (Get-FileHash $store -Algorithm SHA256).Hash.ToLower()
        Receipts = Get-Hash $receiptText
        Staff = Get-Hash $staff
        Count = (Get-Content $store -Raw | ConvertFrom-Json | ForEach-Object { $_ } | Measure-Object).Count
    }
}

try {
    $first = Start-App
    $session = New-Session
    $receipts = @()
    foreach ($pair in @(@(1, 'k15-applicant-approved'), @(1, 'k15-applicant-closed'),
                        @(3, 'k15-applicant-rejected'), @(3, 'k15-applicant-submitted'))) {
        $r = Send-Form $session "/animals/$($pair[0])/apply" "/animals/$($pair[0])/apply" @{ ApplicantId = $pair[1] }
        if ($r.Code -ne 302) { throw "submission failed for $($pair[1])" }
        $receipts += $r.Location
    }
    $null = Send-Form $session '/staff/signin' '/staff/signin' @{ StaffId = 'staff-k15'; AccessCode = 'k15-throwaway-code' }
    $approve = Send-Form $session '/staff' "/staff?handler=Approve&id=$(($receipts[0] -split '/')[-1])" @{}
    $reject = Send-Form $session '/staff' "/staff?handler=Reject&id=$(($receipts[2] -split '/')[-1])" @{}
    if ($approve.Code -ne 302 -or $reject.Code -ne 302) { throw 'decision failed' }

    $saved = Get-Snapshot $receipts
    $records = Get-Content $store -Raw | ConvertFrom-Json
    "BASELINE first start {0} ms, {1} records" -f $first, $saved.Count
    foreach ($r in $records) {
        $last = $r.History[-1]
        "  record status={0} history={1} reviewer={2} reason={3}" -f $r.Status, (($r.History | ForEach-Object { $_.Status }) -join '>'), $last.ReviewerId, $last.Reason
    }
    "  file sha256 {0}" -f $saved.File

    $changed = 0
    for ($i = 1; $i -le 10; $i++) {
        $oldPid = $script:proc.Id
        Stop-App
        $ms = Start-App
        $now = Get-Snapshot $receipts
        $same = ($now.File -eq $saved.File) -and ($now.Receipts -eq $saved.Receipts) -and ($now.Staff -eq $saved.Staff) -and ($now.Count -eq $saved.Count)
        if (-not $same) { $changed++ }
        "RESTART {0,2}: pid {1} -> {2}, healthy after {3} ms, records {4}, file {5}, receipts {6}, staff page {7}" -f $i, $oldPid, $script:proc.Id, $ms, $now.Count,
            ($(if ($now.File -eq $saved.File) { 'same' } else { 'CHANGED' })),
            ($(if ($now.Receipts -eq $saved.Receipts) { 'same' } else { 'CHANGED' })),
            ($(if ($now.Staff -eq $saved.Staff) { 'same' } else { 'CHANGED' }))
    }

    $late = Send-Form (New-Session) '/animals/3/apply' '/animals/1/apply' @{ ApplicantId = 'k15-applicant-late' }
    "AFTER: late application for Milo returned {0}; records {1}" -f $late.Code, (Get-Content $store -Raw | ConvertFrom-Json | ForEach-Object { $_ } | Measure-Object).Count
    "RESULT: {0} of 10 restarts changed data" -f $changed
} finally {
    if ($script:proc -and -not $script:proc.HasExited) { Stop-App }
}

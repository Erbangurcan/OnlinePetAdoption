# K-10 catalog performance

On 20 December 2026, **100 of 100 requests passed** the draft NFR-01
threshold of at least 95 successful catalog responses within two seconds each.
All returned HTTP 200 with the catalog heading. [Raw measurements](CatalogPerformance.csv)
include the first catalog request, which was also the slowest.

| Metric | Milliseconds |
| --- | ---: |
| Minimum | 0.54 |
| Median | 0.99 |
| 95th percentile (95th sorted observation) | 25.22 |
| Maximum | 111.09 |

## Test conditions

- Application revision `5885a63790f868e0703b56cced92cb6f3a83571b` on Windows 11.
- .NET SDK 10.0.300, ASP.NET Core 10.0.8, Release build, Production environment, Python 3.13.17.
- Local Kestrel instance, three synthetic animals, empty application storage.
  Only the health endpoint was checked before the run.
- Each sequential GET uses a fresh loopback TCP connection. Timing covers
  connection setup through reading the response body. The script counts
  non-200 responses, missing catalog markers, errors, timeouts and responses
  over 2,000 ms as failures. It uses a five-second socket timeout and no retries.

## Reproduce from the repository root

Use a fresh test directory on each run. In PowerShell, start the server in one terminal.

```powershell
dotnet build src/OnlinePetAdoption.Web -c Release
$data = Join-Path $env:TEMP ([guid]::NewGuid().ToString())
New-Item -ItemType Directory -Path $data | Out-Null
$env:ASPNETCORE_ENVIRONMENT = "Production"
$env:DOTNET_ENVIRONMENT = "Production"
$env:Logging__LogLevel__Default = "Warning"
Set-Location src/OnlinePetAdoption.Web
dotnet bin/Release/net10.0/OnlinePetAdoption.Web.dll --urls http://127.0.0.1:5088 --Adoptions:StoragePath "$data/applications.json"
```

In a second PowerShell terminal at the repository root, confirm the health
response is Healthy, then run the measurement.

```powershell
Invoke-RestMethod http://127.0.0.1:5088/health
python scripts/catalog_performance.py --output "$env:TEMP/catalog-results.csv"
```

Exit code 0 means the threshold was met. A score below 95 returns 1.
Stop the server with Ctrl+C. Keep the CSV from each comparison run separately.

This single local measurement excludes browser rendering, external network
latency and concurrent users. Repeat it in the agreed test environment
before treating the draft requirement as validated.

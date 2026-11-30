# Client configuration no longer returns the Application Insights instrumentation key

## Summary of the work completed

`GET /api/clientconfiguration/web` and `GET /api/clientconfiguration/app` no longer include `appInsightsTelemetryKey`. The website and the app already send telemetry with `appInsightsConnectionString`.

`WebClient:AppInsights:TelemetryId`, `PwaClient:AppInsights:TelemetryId`, and the Key Vault secret name `appinsights-telemetryid` are removed from the development and production App Configuration catalogs, the secret examples, and the operator docs. Config Bicep does not define those keys. The import script writes the catalog and does not delete a key that has been dropped from it.

Pull request: https://github.com/dertinfo-org/dertinfo-mono/pull/167

## Why the work was completed

The connection string is what the browser SDK needs, and both clients are deployed with it. Leaving the instrumentation key on the response and in App Configuration kept a value that nothing reads. The API still resolves every Key Vault reference in the store at startup, so the catalog and the docs had to stop telling operators to keep that secret.

## Date the work was started

2026-11-30

## Date the work was completed

2026-11-30

## Issues that were encountered on the way

- The keys are not in App Configuration Bicep. They were catalog entries applied by [`Import-DertInfoAppConfiguration.ps1`](../../../infra/scripts/Configuration/Import-DertInfoAppConfiguration.ps1). Removing them from the catalog does not remove them from the live stores.

## References to any best practices that we found

- [Connection strings](https://learn.microsoft.com/en-us/azure/azure-monitor/app/sdk-connection-string) — the connection string replaces the instrumentation key for client telemetry.
- [Configuration](../../technical/infra/configuration.md) — hosted client telemetry uses `APPLICATIONINSIGHTS_CONNECTION_STRING` on the API. Import does not delete keys omitted from the catalog.
- [Secrets and rotation](../../technical/infra/secrets-and-rotation.md) — delete a referenced secret only after its App Configuration keys are gone. The API will not start if a referenced secret is missing.
- [GitHub Flow](https://docs.github.com/en/get-started/using-github/github-flow) — branch and pull request into `main`.

## Any remaining issues that we may wish to address

- After this API is deployed, delete `WebClient:AppInsights:TelemetryId` and `PwaClient:AppInsights:TelemetryId` from `appcs-dev-dertinfo-config-uks` (label `Development`) and `appcs-prd-dertinfo-config-uks` (label `Production`). Then delete the vault secret `appinsights-telemetryid`. Leave the secret while those references are still in the store.
- Follow-up to [issue 165](https://github.com/dertinfo-org/dertinfo-mono/issues/165) and [pull request 166](https://github.com/dertinfo-org/dertinfo-mono/pull/166).

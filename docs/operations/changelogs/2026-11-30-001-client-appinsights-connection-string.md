# Website and app send Application Insights telemetry with the connection string

## Summary of the work completed

The website and the app now initialise `@microsoft/applicationinsights-web` with the Application Insights connection string. `GET /api/clientconfiguration/web` and `GET /api/clientconfiguration/app` return `appInsightsConnectionString`. The API copies that value from the App Service setting `APPLICATIONINSIGHTS_CONNECTION_STRING`, which API infra already sets from the monitoring component for that environment.

The responses still include `appInsightsTelemetryKey`. The new clients do not send it. `WebClient:AppInsights:TelemetryId` and `PwaClient:AppInsights:TelemetryId` stay in App Configuration so those Key Vault references still resolve when the API starts.

Pull request: https://github.com/dertinfo-org/dertinfo-mono/pull/166

## Why the work was completed

Workspace-based Application Insights no longer accepts telemetry sent with only an instrumentation key. The browser SDK was posting to the global endpoint `https://dc.services.visualstudio.com/v2/track`, and development answered 400. Page views, exceptions, and events from the website and the app were dropped in development and in production.

The connection string carries the regional ingestion endpoint. There is one Application Insights component per environment, and the API for that environment already has its connection string. Returning that string keeps the website, the app, the API, and Functions on the same component.

## Date the work was started

2026-11-30

## Date the work was completed

2026-11-30

## Issues that were encountered on the way

- The new API unit tests compile. They did not execute on this machine. The local API process had the API build output locked, and Windows application control blocked assemblies written to another folder.
- The website and app TypeScript projects both compile with the connection string on the SDK config.

## References to any best practices that we found

- [Migrate from instrumentation keys to connection strings](https://learn.microsoft.com/en-us/azure/azure-monitor/app/migrate-from-instrumentation-keys-to-connection-strings) — an instrumentation key alone is retired. The SDK needs the connection string.
- [Connection strings](https://learn.microsoft.com/en-us/azure/azure-monitor/app/sdk-connection-string) — the connection string is not a secret. It identifies the resource and the regional ingestion endpoint.
- [Application Insights JavaScript SDK configuration](https://learn.microsoft.com/en-us/azure/azure-monitor/app/javascript-sdk-configuration) — set `connectionString` on the browser SDK config.
- [Configuration](../../technical/infra/configuration.md) — hosted client settings come from the client-configuration endpoints. The connection string is the API app setting, not a new Key Vault secret.
- [GitHub Flow](https://docs.github.com/en/get-started/using-github/github-flow) — branch and pull request into `main`.

## Any remaining issues that we may wish to address

- Source CD for the API, website, and app starts together on merge. Deploy the API before the website and the app, in development and again in production. Until the API is serving `appInsightsConnectionString`, the new clients leave telemetry off.
- After both new clients are what people load, remove `AppInsightsTelemetryKey` from the client-configuration response. [Issue 165](https://github.com/dertinfo-org/dertinfo-mono/issues/165).
- Removing that field does not allow deletion of `appinsights-telemetryid`. Remove the App Configuration Key Vault references for `WebClient:AppInsights:TelemetryId` and `PwaClient:AppInsights:TelemetryId` first. The API will not start if a referenced secret is missing.
- Confirm a track POST from a development client is accepted and the event appears in `appi-dev-dertinfo-monitoring-uks`.

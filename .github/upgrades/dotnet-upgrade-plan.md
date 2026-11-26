# .NET 8 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8 upgrade.
3. Upgrade ABSettingsSer/ABSettingsSer.csproj.

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

No projects are excluded.

### Aggregate NuGet packages modifications across all projects

NuGet packages used across all selected projects or their dependencies that need version update in projects that reference them.

| Package Name | Current Version | New Version | Description |
|:-------------|:---------------:|:-----------:|:------------|
| log4net      | 2.0.12          | 3.6.0       | Security vulnerability |

### Project upgrade details
This section contains details about each project upgrade and modifications that need to be done in the project.

#### ABSettingsSer/ABSettingsSer.csproj modifications

Project properties changes:
- Target framework should be changed from `net452` to `net8.0-windows`.

NuGet packages changes:
- `log4net` should be updated from `2.0.12` to `3.6.0` (*security vulnerability*).

Other changes:
- Resolve the `AB.Service` `1.1.24520.43` compatibility issue. Analysis found no supported version; determine an appropriate compatible alternative or remediation without assuming the package should be removed.
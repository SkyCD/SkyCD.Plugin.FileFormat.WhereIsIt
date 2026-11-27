# Where Is It? plugin for SkyCD

Import Where Is It? XML reports.



## Install and use

Open the plugin marketplace in SkyCD 3 Options, search for **Where Is It?**, and install the plugin. Select the catalog or report you want to import in SkyCD. Use the original application to export a report if your catalog version needs one.

## Run the tests

With the .NET 10 SDK and read access to the SkyCD GitHub Packages NuGet source, run:

    dotnet test tests/SkyCD.Plugin.FileFormat.WhereIsIt.Tests/SkyCD.Plugin.FileFormat.WhereIsIt.Tests.csproj -c Release

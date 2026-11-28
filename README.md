# Where Is It? plugin for SkyCD

Import Where Is It? XML reports.

[Where Is It? homepage (archived)](https://web.archive.org/web/20160425234032if_/https://www.whereisit-soft.com/)

## Install and use

Open the plugin marketplace in SkyCD 3 Options, search for **Where Is It?**, and install the plugin. Select the catalog or report you want to import in SkyCD. Use the original application to export a report if your catalog version needs one.

## Run the tests

With the .NET 10 SDK and read access to the SkyCD GitHub Packages NuGet source, run:

    dotnet test tests/SkyCD.Plugin.FileFormat.WhereIsIt.Tests/SkyCD.Plugin.FileFormat.WhereIsIt.Tests.csproj -c Release

## License

[MIT](LICENSE). The [original SkyCD notice](NOTICE-SkyCD-BSD-2-Clause.txt) applies to code extracted from SkyCD. Bundled dependencies retain their own licenses.

[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.FileFormat.WhereIsIt?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.FileFormat.WhereIsIt?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.WhereIsIt/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.FileFormat.WhereIsIt/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.WhereIsIt/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.FileFormat.WhereIsIt/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.WhereIsIt/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Where Is It?

SkyCD can open reports exported by [Where Is It?](https://web.archive.org/web/20160425234032if_/https://www.whereisit-soft.com/),
an old program for [Windows](https://www.microsoft.com/en-us/windows) that kept a list of every file and folder
on your hard drives. Export such a list as an XML report (a text file format programs use for structured lists),
and this plugin lets SkyCD open it as an ordinary catalog: browse the disks, folders and files the report recorded,
search them, and see the details Where Is It? stored, such as sizes, dates and descriptions. Importing is read-only:
SkyCD never changes the report file and cannot save this format back.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "Where Is It?" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.FileFormat.WhereIsIt.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.WhereIsIt/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the files from `lib/net10.0/` (the plugin
   assembly and its `.deps.json`) into a new folder under your SkyCD plugin folder
   (set under **Options → Plugins → Plugin folder**). The package carries no copy of the SkyCD SDK
   assembly, because SkyCD provides that one itself.
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

## Opening a Where Is It? report

1. In Where Is It?, export the disk list as an XML report, for example with the export named
   "List of all cataloged files and folders on selected disks". Older versions of the program may
   need a separate report generator; save the result as an `.xml` file, for example `HomeArchive.xml`.
2. In SkyCD, choose **File → Open…** (`Ctrl+O`) and pick the report file. The file picker lists
   **Where Is It? XML Report (*.xml)** as a file type.
3. SkyCD recognizes the report by its contents, so other `.xml` files are never imported by
   mistake. If the file is not a Where Is It? report, SkyCD says so instead of importing it.
4. The report opens as a catalog. Each disk in the report becomes a top level entry, and its folders
   and files appear nested underneath. The plugin adds no settings page and no window of its own.

## What gets imported

- **Disks**: each distinct disk name becomes one volume entry, carrying `DiskType`, `DiskNumber`
  and `DiskLocation` when the report recorded them.
- **Folders**: built from the recorded backslash paths, with missing intermediate folders created
  automatically.
- **Files**: the name plus extension, the recorded size (values above 4 GiB work), and the properties
  `Date`, `Time`, `Crc32`, `OriginalPath`, `Category`, `Flag` and `Description`, each present only
  when the report carried it. Dates that SkyCD recognizes also get a normalized `DateNormalized` and
  `TimeNormalized` property in `yyyy-MM-dd` and `HH:mm:ss` form.
- **Unknown values**: fields the importer does not know are kept as extra properties, so no recorded
  information is lost.
- **Skipping, with reasons**: entries from unregistered demo versions (marked `*** DEMO ***`), entries
  with missing required fields, and duplicates are skipped and counted in the import notes instead of
  breaking the import. Reports that record whole disks instead of files are rejected as unsupported.
- **Merging**: importing another report for a disk name that already exists enriches that volume
  instead of creating a second copy.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.WhereIsIt/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK; the project builds against the published `SkyCD.SDK`
  package, so no SkyCD host checkout is needed. Restore requires access to the SkyCD GitHub
  Packages feed.
- Build and test: `dotnet build src/SkyCD.Plugin.FileFormat.WhereIsIt -c Release` and
  `dotnet test tests/SkyCD.Plugin.FileFormat.WhereIsIt.Tests -c Release`.

## License

[MIT](LICENSE). Bundled dependencies retain their own licenses.
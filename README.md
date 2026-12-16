[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.FileFormat.WhereIsIt?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.FileFormat.WhereIsIt?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.WhereIsIt/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.FileFormat.WhereIsIt/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.WhereIsIt/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.FileFormat.WhereIsIt/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.WhereIsIt/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Where Is It?

SkyCD can open the disk reports exported by [Where Is It?](https://web.archive.org/web/20160425234032if_/https://www.whereisit-soft.com/),
an old program for [Windows](https://www.microsoft.com/en-us/windows) that listed every file and folder
on your drives. An exported report is one `.xml` file, a text format programs use for structured lists,
and this plugin opens it as an ordinary catalog: you browse the disks, folders and files the report
recorded, search them, and read the details Where Is It? stored, such as sizes, dates and descriptions.
Importing is read-only: SkyCD never changes the report file and cannot save this format back.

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

## Opening a report

Choose **File → Open…** (`Ctrl+O`), set the file type list to **Where Is It? XML Report (*.xml)** or
**All supported files**, and pick your report file, for example `HomeArchive.xml`. The plugin adds no
settings page and no window of its own.

## What this plugin supports

SkyCD reads the file contents to confirm the file is a Where Is It? report, so unrelated `.xml` files are
never imported by mistake. Imported from each report:

- **Disks**: one top level entry per disk name the report records, named after the disk, for example
  `Backup`. Records that name the same disk share that one entry.
- **Folders**: built from the recorded paths, and intermediate folders are created when a record names
  only a deeper path.
- **Files**: named from the recorded name plus extension, and sized in whole bytes, so a file above
  4 GiB imports with its real size.

**Stored details** on Properties (`Alt+Enter`), each present only when the report carried it:

- A disk entry carries `DiskType`, `DiskNumber` and `DiskLocation`.
- A file or folder entry carries `OriginalPath` with the path exactly as the report wrote it, plus
  `Crc32`, `Category`, `Flag`, `Description` and the recorded `Date` and `Time`.
- When the recorded `Date` or `Time` parses, SkyCD adds a `DateNormalized` property in `yyyy-MM-dd` form
  and a `TimeNormalized` property in `HH:mm:ss` form. A value that does not parse is kept as written and
  gets no normalized property.
- Fields the importer does not know are kept as extra properties named after the element, for example
  `WhereIsIt.CHECKSUM`, and named in the import notes, so no recorded information is lost.

Not supported:

- **Saving back**: SkyCD cannot write or export this format; the report file is never changed.
- **Disk level reports**: a report whose records describe whole disks instead of files and folders is
  refused.
- **Incomplete records**: a record with no disk name, no path or no name is skipped and counted in the
  import notes. The same happens to records from an unregistered copy of the program, which carry
  `*** DEMO ***` placeholder values, and to two records that land on the same name inside one folder.
- **Reports emptied by skipping**: when every record is skipped, SkyCD reports the report as empty.
- **Sizes it cannot read**: a size the report leaves out or writes as text becomes `0`.
- **Nested records**: a record inside another record is refused.
- **Very large reports**: a report over 1,000,000 records, nested deeper than 256 levels, or longer than
  268 million characters is refused.
- **Damaged XML**: a report that cannot be read produces an error instead of a partial catalog.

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
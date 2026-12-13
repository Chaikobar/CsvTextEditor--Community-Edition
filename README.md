# CsvTextEditor Community Edition (Init-Release v1) 

Community fork of [WildGums/CsvTextEditor](https://github.com/WildGums/CsvTextEditor) 
featuring pre-built releases, updated dependencies, a fresh Deep Cyan UI theme, and multi-language support.
This fork is an enhanced version of the original CsvTextEditor by WildGums, 
expanded with new features including a Language Selector, custom language file import (automatic or manual), 
and a standalone Deep Cyan accent theme.

An extensive revision was necessary to build the new CsvTextEditor Community Edition. 
In particular, hardcoded UI strings were separated into a consolidated .json language file: 
(src/CsvTextEditor/Languages/en-US.json) 
to make translations easy to add. Feel free to translate en-US.json into your language and submit it via a Pull Request!

### What's New in the Community Edition

• True Dark Mode & System Theme: Automatic Windows theme detection (System), plus dedicated Light and Dark modes 
(including a dark editor background).

• Multi-Language Support: Built-in English (en-US) and German (de-DE), 
plus a new Language Selector with .json import right inside the Settings screen.

• Fresh Deep Cyan Accent: Updated UI styling (#0097A7) to clearly distinguish it from standard spreadsheet tools.

Is a free, simple to use csv text editor application.

It is built with:

- [Orchestra](https://github.com/WildGums/Orchestra)
- [Orc.CsvTextEditor](https://github.com/WildGums/Orc.CsvTextEditor)
- [AvalonEdit](http://avalonedit.net/) 
- Loosely implements [Elastic-tabstops](http://nickgravgaard.com/elastic-tabstops/)
  in the background (i.e. instead of tabstops we use commas as the separators).

We have purposely kept the control simple.

We welcome all pull requests, however please discuss large feature implementations ahead of time.

## Download

Download the latest version from:

Community Edition [GitHub Repository](https://github.com/Chaikobar/CsvTextEditor--Community-Edition/releases)

or from the original WildGums Repository: 
[GitHub Repo](https://github.com/WildGums/CsvTextEditor/releases)


## Requirements

.NET 4.6.2 or above

## Goal

We work with a lot of csv files on a daily basis and wanted a no-nonsense, quick and simple tool to edit csv files.

We found that Excel reformats csv files  when saving a file, which causes us a lot of issues. 
(Like changing date formats and stripping out leading '0').

Essentially CsvTextEditor is a simple "text editor" with some extra features that make it easy to edit csv files 
and will not reformat the file in anyway.

## Limitations

Please read this section carefully.

### Speed

The control is effective with relatively small csv files. 
It **is not** designed to deal with large files with more than 100K rows or over 1MB in size.

Our use case is typically 20 columns (or less) and a few hundred rows.

We would welcome any efforts to improve the performance if someone was willing to tackle this issue.

### Csv format

**We only support _simple_ comma separated files**. We do not support embedded new lines within quoted fields.

Quoted values (RFC 4180) are supported: values containing commas can be wrapped in double quotes (e.g. `"Andrew Stanton, Esq"`). 
Use **Ctrl+Q** or the **Quote column** ribbon button to toggle quotes on the current column value.

## Features

- All the features available in AvalonEdit are also available in CsvTextEditor
- Display the columns using elastic formating
- Line and column number are in the status bar (bottom right corner)
- Highlight word (Just select some characters or double click on a word and the same occurrences will be highlighted.)
- Easy navigation between "cells" (Arrows, Tab, SHIFT + Tab)
- Undo/Redo
- Column widths will automatically re-adjust after editing
- Syntax highlighting (Numbers are shown in blue font)
- Automatically highlight "True/False" and  "Yes/No" values
- Word hints based on existing values in the column will be shown as you type

- **ShortCut Keys**:
  - Delete lines ("CTRL +L")
  - Duplicate lines ("CTRL + D")
  - Add columns (",")
  - Delete columns ("CTL + ,")
  - Quote/unquote column value ("CTRL + Q")
  - Search and replace ("CTRL + F") (Search will also highlight all occurrences in the file)

- **Commands**:
  - Remove duplicate rows
  - Remove blank lines
  - Trim (remove whitespaces from the beginning or end of) cell values

## Screenshots

![CsvTextEditor main window](doc/images/CsvTextEditor.png)

![Find and replace](doc/images/FindAndReplace.png)

![Features](doc/images/Features.png)

## License

MIT License

# WinForms Mini Projects

A collection of small Windows Forms applications built with C# for practicing common desktop UI controls and interactions.

The projects are independent exercises that cover text boxes, forms and validation, rich-text formatting, checked lists, tab controls, and file browsing.

## Projects

| Project | Description |
|---|---|
| `TitleSwap` | Changes the application window title using language buttons |
| `SwapText` | Moves textbox content into a rich text box and appends the triggering button name |
| `DataEntry_1` | Collects name, address, profession, and age with validation and help text |
| `DataEntry_2` | Extends form data entry with programmer and gender controls |
| `TextEditor` | Formats selected rich-text content, changes font size, opens/saves files, and opens links |
| `CheckedList` | Adds items to a checked list and copies checked entries into a list box |
| `TabControl` | Demonstrates a basic tabbed interface and message display |
| `FileExplorer` | Browses `C:\`, navigates folders, opens files, changes views, and tracks the back location |

## Features

- Text and rich-text editing
- Basic and complex form validation
- Numeric-only age input
- Radio buttons and checkboxes
- Window-title manipulation
- Bold, underline, italic, alignment, and font-size controls
- File open/save behavior
- Checked and regular list controls
- Tabbed UI controls
- A simple file and folder browser

## Technology

- C#
- .NET 8 Windows Forms
- .NET 10 Windows Forms for `CheckedList`
- Visual Studio project and solution files

## Getting Started

### Prerequisites

- Windows
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) for `CheckedList`

### Run a project

Open the repository in Visual Studio and select a project solution, or run a project from PowerShell.

For example:

```powershell
dotnet run --project "TitleSwap/TitleSwap/TitleSwap.csproj"
```

Other project entry points include:

```text
SwapText/SwapText/Swap Textbox Content MiniProj.csproj
DataEntry_1/DataEntry_1/DataEntry_1.csproj
DataEntry_2/DataEntry_2/DataEntry_2.csproj
TextEditor/TextEditor/TextEditor.csproj
CheckedList/CheckedList/CheckedList.csproj
TabControl/TabControl/TabControl.csproj
FileExplorer/FileExplorer/FileExplorer.csproj
```

## Project Structure

```text
WinForms-MiniProjects/
├── TitleSwap/
├── SwapText/
├── DataEntry_1/
├── DataEntry_2/
├── TextEditor/
├── CheckedList/
├── TabControl/
└── FileExplorer/
```

Each top-level folder contains a Visual Studio solution and a corresponding WinForms project.

## Notes

- `FileExplorer` starts by listing `C:\`; behavior may differ if that drive or folder is unavailable.
- `TextEditor` uses a fixed file path or name managed by the designer implementation.
- The projects are primarily learning exercises and do not share a single application shell.

## Repository

GitHub: [MuggyBG/WinForms-MiniProjects](https://github.com/MuggyBG/WinForms-MiniProjects)

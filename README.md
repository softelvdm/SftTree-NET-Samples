# SftTree/NET Samples

C# and VB.NET sample projects for **SftTree/NET 3.0**, a Windows Forms tree control with multiple columns (a tree grid, also called a TreeListView) for .NET 10 and the .NET Framework.

![SftTree/NET with row headers, tree lines, item images, a splitter bar, column headers and footers](images/sfttree-net.png)

**[Product page and free trial](https://softelvdm.com/Store/Product-Detail/Name/SftTree%20NET%203%200?ProductId=3119)** · **[Documentation](https://softelvdm.com/Documentation/SftTree%20NET%203%200)**

## What SftTree/NET does

- Hierarchical items in multiple columns, with variable item height
- Cells built from parts: text, images, buttons, check boxes, radio buttons, dropdown buttons and progress bars
- Column headers and footers with one or more rows, row headers with optional row numbers, and a splitter bar
- Single and multiple item or cell selection, sorting, cell editing, cell merging, and drag and drop
- Data binding to lists, `DataTable`, `DataSet` and `BindingSource`, with the hierarchy defined by keys or child lists
- Dark mode that follows the application or the Windows setting (`DarkMode` set to `Application` or `Auto`), Windows High Contrast, Per-Monitor v2 DPI, and UI Automation for screen readers
- .NET 10 (or later) and .NET Framework 4.7 (or later), Visual Studio 2019 or later
- Applications you build with SftTree/NET ship royalty-free

## Samples

| Sample | C# | VB.NET | Shows |
| --- | --- | --- | --- |
| DemoSample | [CSharp/DemoSample](CSharp/DemoSample) | [VB/DemoSample](VB/DemoSample) | An overview of the tree control's features |
| DragDrop | [CSharp/DragDrop](CSharp/DragDrop) | [VB/DragDrop](VB/DragDrop) | Copying and moving items within one tree and between two trees with drag and drop |
| EventViewer | [CSharp/EventViewer](CSharp/EventViewer) | [VB/EventViewer](VB/EventViewer) | The events the tree control raises |
| ExploreAssembly | [CSharp/ExploreAssembly](CSharp/ExploreAssembly) | [VB/ExploreAssembly](VB/ExploreAssembly) | Loading child items only when their parent is expanded |
| XMLProps | [CSharp/XMLProps](CSharp/XMLProps) | [VB/XMLProps](VB/XMLProps) | Options shown as check boxes and radio buttons, built from an XML document |

The documentation's [Samples](https://softelvdm.com/Documentation/SftTree%20NET%203%200/Topic/g_samples) topic has a page for each sample.

## Building the samples

1. Install SftTree/NET from the [product page](https://softelvdm.com/Store/Product-Detail/Name/SftTree%20NET%203%200?ProductId=3119). The free trial works. Setup installs the control in `C:\Program Files (x86)\Softelvdm\SftTree NET 3.0\Bin`, where the sample projects look for it.
2. Open a sample's `.sln` file in Visual Studio and run it.

If the control is installed in another folder, set the `SftTreeNETBin` environment variable to its `Bin` folder, or change the default in `Directory.Build.props`.

The samples are .NET Framework 4.8 projects. A .NET 10 project references the `Softelvdm.SftTreeNET` NuGet package that Setup installs, as described in [Using SftTree/NET with .NET 10](https://softelvdm.com/Documentation/SftTree%20NET%203%200/Topic/g_dotnet10).

## AI coding assistants

GitHub Copilot, Claude Code and other assistants that support remote MCP servers can search and read the SftTree/NET documentation through `https://softelvdm.com/mcp` after you sign in once with a softelvdm.com account. The documentation is also published as [llms.txt](https://softelvdm.com/llms.txt).

## License

The sample code in this repository is available under the [MIT License](LICENSE), so you can copy it into your own applications. SftTree/NET itself is commercial software, licensed under the [Softel vdm License Agreement](https://softelvdm.com/Purchase/License%20Agreement).

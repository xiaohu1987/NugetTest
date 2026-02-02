# NugetTest

[![NuGet](https://img.shields.io/nuget/v/NugetTest.svg)](https://www.nuget.org/packages/NugetTest)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

A powerful .NET utility library for common business operations.

## Features

- ✅ **Excel Processing** - Easy reading and writing of Excel files
- ✅ **PDF Generation** - Create professional PDF reports
- ✅ **Extension Methods** - Useful string and collection extensions
- ✅ **.NET 6+ Support** - Modern .NET with async/await support

## Installation

```bash
dotnet add package NugetTest
```

## Quick Start

### Excel Processing

```csharp
using MyUtilityLibrary;

// Read Excel file
var data = ExcelHelper.ReadExcel<MyModel>("data.xlsx");

// Write to Excel
ExcelHelper.WriteExcel(data, "output.xlsx");
```

### PDF Generation

```csharp
using MyUtilityLibrary;

PdfHelper.GenerateReport(reportData, "template.docx", "output.pdf");
```

### String Extensions

```csharp
using MyUtilityLibrary;

var text = "hello world";
var title = text.ToTitleCase(); // "Hello world"

var isEmpty = "  ".IsNullOrWhiteSpace(); // true
```

## Examples

Check out the [Examples](./examples/) folder for more usage examples.

## Documentation

Full API documentation available at: [https://xiaohu1987.github.io/NugetTest](https://xiaohu1987.github.io/NugetTest)

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Support

- 🐛 [Report a bug](https://github.com/xiaohu1987/NugetTest/issues)
- 💡 [Request a feature](https://github.com/xiaohu1987/NugetTest/issues)
- 📖 [Ask a question](https://github.com/xiaohu1987/NugetTest/discussions)

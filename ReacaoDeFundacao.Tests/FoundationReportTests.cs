using OfficeOpenXml;
using ReacaoDeFundacao.Calculation;
using ReacaoDeFundacao.Models;
using ReacaoDeFundacao.Services;
using Xunit;

namespace ReacaoDeFundacao.Tests;

public sealed class FoundationReportTests
{
    [Fact]
    public void ExportedWorkbookContainsNodeReactionsAndGlobalResultsForFourSupports()
    {
        var inputPath = Path.Combine(AppContext.BaseDirectory, "exemplos", "quatro-apoios.xml");
        var reactions = new XmlParserService().ParseFile(inputPath);
        var quadrants = new Dictionary<string, Quadrant>
        {
            ["AP-01"] = Quadrant.P,
            ["AP-02"] = Quadrant.X,
            ["AP-03"] = Quadrant.XY,
            ["AP-04"] = Quadrant.Y
        };
        var structure = new StructureGroup("Base retangular") { DistanceX = 6, DistanceY = 10 };
        foreach (var reaction in reactions)
            structure.Nodes.Add(new GroupedNode(reaction, quadrants[reaction.JointLabel]));

        var results = new CalculationService().ProcessStructure(structure);
        var output = new FileInfo(Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.xlsx"));
        try
        {
            new ExcelExportService().GenerateExcel(output.FullName, structure, results);

            using var workbook = new ExcelPackage(output);
            var sheet = workbook.Workbook.Worksheets["Cálculo"];
            Assert.Equal("Vento A", sheet.Cells["A4"].Text);
            Assert.Equal(new[] { "FX", "FY", "FZ", "MX", "FY", "MY", "FX", "FZ" },
                sheet.Cells["C2:J2"].Select(cell => cell.Text));
            Assert.Equal(new[] { "ton", "ton", "ton", "ton x m", "ton", "ton x m", "ton", "ton" },
                sheet.Cells["C3:J3"].Select(cell => cell.Text));
            Assert.Equal(7, sheet.Dimension.End.Row);
            Assert.Equal(new double[] { 1, 1, -2, -1 }, ReadNumbers(sheet, "B4:E4"));
            Assert.Equal(new double[] { 2, -2, 1, 2 }, ReadNumbers(sheet, "B5:E5"));
            Assert.Equal(new double[] { 3, 3, 0, -3 }, ReadNumbers(sheet, "B6:E6"));
            Assert.Equal(new double[] { 4, 0, -4, -4 }, ReadNumbers(sheet, "B7:E7"));
            Assert.Equal(new double[] { -12, -5, -40, 2, -6 }, ReadNumbers(sheet, "F4:J4"));
        }
        finally
        {
            File.Delete(output.FullName);
        }
    }

    private static double[] ReadNumbers(ExcelWorksheet sheet, string address) =>
        sheet.Cells[address].Select(cell => Assert.IsType<double>(cell.Value)).ToArray();
}

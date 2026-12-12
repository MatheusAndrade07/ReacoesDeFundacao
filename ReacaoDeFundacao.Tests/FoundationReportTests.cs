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

    [Fact]
    public void ExportKeepsTheGoverningReactionAndSeparatesLoadCaseTotals()
    {
        var structure = new StructureGroup("Base de teste") { DistanceX = 6, DistanceY = 10 };
        structure.Nodes.Add(Support("2", Quadrant.P, 0, 29.41995, -9.80665));
        structure.Nodes.Add(Support("1", Quadrant.P, 98.0665, 98.0665, -19.6133));
        structure.Nodes.Add(Support("1", Quadrant.X, 9.80665, -9.80665, -9.80665));
        structure.Nodes.Add(Support("1", Quadrant.P, -19.6133, 9.80665, 39.2266));

        var rows = new CalculationService().ProcessStructure(structure);
        var output = new FileInfo(Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.xlsx"));
        try
        {
            new ExcelExportService().GenerateExcel(output.FullName, structure, rows);
            using var workbook = new ExcelPackage(output);
            var sheet = workbook.Workbook.Worksheets["Cálculo"];

            Assert.Equal(6, sheet.Dimension.End.Row);
            Assert.Equal("1", sheet.Cells["A4"].Text);
            Assert.Equal("2", sheet.Cells["A6"].Text);
            Assert.Contains("A4:A5", sheet.MergedCells);
            Assert.Equal(new double[] { 1, -2, 1, -4 }, ReadNumbers(sheet, "B4:E4"));
            Assert.Equal(new double[] { 2, 1, -1, 1 }, ReadNumbers(sheet, "B5:E5"));
            Assert.Equal(new double[] { 1, 0, 3, 1 }, ReadNumbers(sheet, "B6:E6"));
            Assert.Equal(new double[] { -15, 0, 15, -1, -3 }, ReadNumbers(sheet, "F4:J4"));
            Assert.Equal(new double[] { 3, 3, -5, 0, 1 }, ReadNumbers(sheet, "F6:J6"));
        }
        finally
        {
            File.Delete(output.FullName);
        }
    }

    private static GroupedNode Support(string loadCase, Quadrant quadrant, double longitudinal,
        double transverse, double vertical) =>
        new(new ReactionData
        {
            LoadCase = loadCase,
            JointLabel = quadrant.ToString(),
            LongForce = longitudinal,
            TranForce = transverse,
            VertForce = vertical
        }, quadrant);

    private static double[] ReadNumbers(ExcelWorksheet sheet, string address) =>
        sheet.Cells[address].Select(cell => Assert.IsType<double>(cell.Value)).ToArray();
}

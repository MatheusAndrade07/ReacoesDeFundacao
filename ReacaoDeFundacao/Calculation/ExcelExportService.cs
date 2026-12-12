using System.Collections.Generic;
using System.IO;
using System.Drawing;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using ReacaoDeFundacao.Models;

namespace ReacaoDeFundacao.Calculation
{
    public class ExcelExportService
    {
        public void GenerateExcel(string filePath, StructureGroup structure, List<FoundationRow> rows)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Cálculo");

                ws.Cells.Style.Font.Name = "Calibri";
                ws.Cells.Style.Font.Size = 11;
                ws.View.ShowGridLines = true;

                ws.Cells["B1:E1"].Merge = true;
                ws.Cells["B1"].Value = "Reações por Nó";
                ws.Cells["B1"].Style.Font.Bold = true;
                ws.Cells["B1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells["B1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                
                ws.Cells["F1:J1"].Merge = true;
                ws.Cells["F1"].Value = "Reações Globais";
                ws.Cells["F1"].Style.Font.Bold = true;
                ws.Cells["F1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells["F1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;               

                ws.Cells["A2:A3"].Merge = true;
                ws.Cells["A2"].Value = "Hipótese";

                ws.Cells["B2:B3"].Merge = true;
                ws.Cells["B2"].Value = "Nó";

                ws.Cells["C2"].Value = "FX";
                ws.Cells["D2"].Value = "FY";
                ws.Cells["E2"].Value = "FZ";

                ws.Cells["C3"].Value = "ton";
                ws.Cells["D3"].Value = "ton";
                ws.Cells["E3"].Value = "ton";

                ws.Cells["F2"].Value = "MX";
                ws.Cells["G2"].Value = "FY";
                ws.Cells["H2"].Value = "MY";
                ws.Cells["I2"].Value = "FX";
                ws.Cells["J2"].Value = "FZ";

                ws.Cells["F3"].Value = "ton x m";
                ws.Cells["G3"].Value = "ton";
                ws.Cells["H3"].Value = "ton x m";
                ws.Cells["I3"].Value = "ton";
                ws.Cells["J3"].Value = "ton";

                using (var range = ws.Cells[2, 1, 2, 10]) range.Style.Font.Bold = true; 
                using (var range = ws.Cells[3, 3, 3, 10]) range.Style.Font.Bold = false; 

                using (var range = ws.Cells[2, 1, 3, 10])
                {
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                }
                
                int startDataRow = 4;
                int currentRow = startDataRow;

                string lastHipotese = "";

                foreach (var row in rows)
                {
                    if (row.Hipótese != lastHipotese)
                    {
                        ws.Cells[currentRow, 1].Value = row.Hipótese;
                        lastHipotese = row.Hipótese;
                        
                        ws.Cells[currentRow, 6].Value = row.GlobalMX;  
                        ws.Cells[currentRow, 7].Value = row.GlobalFY; 
                        ws.Cells[currentRow, 8].Value = row.GlobalMY;  
                        ws.Cells[currentRow, 9].Value = row.GlobalFX;  
                        ws.Cells[currentRow, 10].Value = row.GlobalFZ; 
                    }
                    else
                    {
                        ws.Cells[currentRow, 1].Value = null;
                    }

                    ws.Cells[currentRow, 2].Value = row.NoId;
                    ws.Cells[currentRow, 3].Value = row.FX;
                    ws.Cells[currentRow, 4].Value = row.FY;
                    ws.Cells[currentRow, 5].Value = row.FZ;

                    currentRow++;
                }

                int lastRow = currentRow - 1;
                
                if (lastRow >= startDataRow)
                {
                    MergeColumnEmptyCells(ws, 1, startDataRow, lastRow);

                    for (int col = 6; col <= 10; col++)
                    {
                        MergeColumnEmptyCells(ws, col, startDataRow, lastRow);
                    }
                }
                
                var fullTableRange = ws.Cells[1, 1, lastRow, 10];

                fullTableRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                fullTableRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                fullTableRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                fullTableRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;

                ws.Cells[startDataRow, 1, lastRow, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[startDataRow, 1, lastRow, 2].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                var numRange = ws.Cells[startDataRow, 3, lastRow, 10];
                numRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                numRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                numRange.Style.Numberformat.Format = "0.00";

                ws.Column(1).Width = 8.57; 
                ws.Column(2).Width = 5.29;  
                ws.Column(3).Width = 6; 
                ws.Column(4).Width = 6; 
                ws.Column(5).Width = 6; 

                ws.Column(6).Width = 7; 
                ws.Column(7).Width = 7; 
                ws.Column(8).Width = 7; 
                ws.Column(9).Width = 7; 
                ws.Column(10).Width = 7; 

                FileInfo file = new FileInfo(filePath);
                package.SaveAs(file);
            }
        }

        private void MergeColumnEmptyCells(ExcelWorksheet ws, int colIndex, int startRow, int lastRow)
        {
            for (int i = startRow; i <= lastRow; i++)
            {
                bool isStartOfGroup = false;

                if (colIndex == 1 && ws.Cells[i, colIndex].Value != null) isStartOfGroup = true;

                if (colIndex > 1 && ws.Cells[i, 1].Value != null) isStartOfGroup = true;

                if (isStartOfGroup)
                {
                    int rangeStart = i;
                    int rangeEnd = i;
                    for (int j = i + 1; j <= lastRow; j++)
                    {
                        if (ws.Cells[j, 1].Value == null) 
                        {
                            rangeEnd = j;
                        }
                        else
                        {
                            break;
                        }
                    }
                    if (rangeEnd > rangeStart) ws.Cells[rangeStart, colIndex, rangeEnd, colIndex].Merge = true;
                    i = rangeEnd;
                }
            }
        }
    }
}
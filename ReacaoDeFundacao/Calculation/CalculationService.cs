using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ReacaoDeFundacao.Models;

namespace ReacaoDeFundacao.Calculation
{
    public class CalculationService
    {
        private const double KnToTonFactor = 0.1019716213;

        private const double KnToTonFactorNegative = -0.1019716213;


        public List<FoundationRow> ProcessStructure(StructureGroup structure)
        {
            var rows = new List<FoundationRow>();

            foreach (var node in structure.Nodes)
            {
                int nodeId = GetNodeIdFromQuadrant(node.AssignedQuadrant);
                string loadCaseName = node.OriginalData.LoadCase;

                var row = new FoundationRow
                {
                    Hipótese = loadCaseName,
                    NoId = nodeId,
                    FX = Math.Round(node.OriginalData.LongForce * KnToTonFactor, 2),
                    FY = Math.Round(node.OriginalData.TranForce * KnToTonFactor, 2),
                    FZ = Math.Round(node.OriginalData.VertForce * KnToTonFactorNegative, 2)
                };

                rows.Add(row);
            }

            var cleanRows = rows
                .GroupBy(r => new { r.Hipótese, r.NoId })
                .Select(g => g.OrderByDescending(x => Math.Abs(x.FZ)).First())
                .ToList();
            
            var groupedByHypothesis = cleanRows.GroupBy(r => r.Hipótese).ToList();

            foreach (var group in groupedByHypothesis)
            {
                double f1 = group.FirstOrDefault(r => r.NoId == 1)?.FZ ?? 0.0;
                double f2 = group.FirstOrDefault(r => r.NoId == 2)?.FZ ?? 0.0;
                double f3 = group.FirstOrDefault(r => r.NoId == 3)?.FZ ?? 0.0;
                double f4 = group.FirstOrDefault(r => r.NoId == 4)?.FZ ?? 0.0;

                double distX = structure.DistanceX;
                double distY = structure.DistanceY;

                double valMX = ((f1 + f4) * (distX / 2.0)) - ((f2 + f3) * (distX / 2.0));

                double valMY = ((f3 + f4) * (distY / 2.0)) - ((f1 + f2) * (distY / 2.0));

                double valGlobalFX = group.Sum(r => r.FX);
                double valGlobalFY = group.Sum(r => r.FY);
                double valGlobalFZ = group.Sum(r => r.FZ);

                foreach (var row in group)
                {
                    row.GlobalMX = Math.Round(valMX, 2);
                    row.GlobalMY = Math.Round(valMY, 2);
                    row.GlobalFX = Math.Round(valGlobalFX, 2);
                    row.GlobalFY = Math.Round(valGlobalFY, 2);
                    row.GlobalFZ = Math.Round(valGlobalFZ, 2);
                }
            }
            
            return cleanRows
                .OrderBy(r => IsNumeric(r.Hipótese) ? 0 : 1)
                .ThenBy(r => GetNumericPrefix(r.Hipótese))
                .ThenBy(r => GetAlphaSuffix(r.Hipótese))
                .ThenBy(r => r.NoId)
                .ToList();
        }

        private int GetNodeIdFromQuadrant(Quadrant q)
        {
            switch (q)
            {
                case Quadrant.P: return 1;
                case Quadrant.X: return 2;
                case Quadrant.XY: return 3;
                case Quadrant.Y: return 4;
                default: return 0;
            }
        }

        private static bool IsNumeric(string s)
        {
            return Regex.IsMatch(s, @"^\d+$");
        }

        private static int GetNumericPrefix(string s)
        {
            var match = Regex.Match(s, @"^\d+");
            if (match.Success && int.TryParse(match.Value, out int result))
            {
                return result;
            }
            return int.MaxValue;
        }

        private static string GetAlphaSuffix(string s)
        {
            var match = Regex.Match(s, @"\D+$");
            return match.Success ? match.Value : string.Empty;
        }
    }
}
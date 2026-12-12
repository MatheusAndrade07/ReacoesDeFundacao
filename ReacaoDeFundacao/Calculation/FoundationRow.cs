using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReacaoDeFundacao.Models
{
    public class FoundationRow
    {
        public string Hipótese { get; set; }
        public int NoId { get; set; }
        public double FX { get; set; }
        public double FY { get; set; }
        public double FZ { get; set; }   
        public double GlobalMX { get; set; }
        public double GlobalMY { get; set; }
        public double GlobalFX { get; set; }
        public double GlobalFY { get; set; }
        public double GlobalFZ { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReacaoDeFundacao.Models
{
    public class ReactionData
    {
        public string LoadCase { get; set; }  
        public string JointLabel { get; set; }
        public double VertForce { get; set; }  
        public double LongForce { get; set; }  
        public double TranForce { get; set; }
        public string DisplayText { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReacaoDeFundacao.Models
{
    public class StructureGroup
    {
        public string Name { get; set; }
        public double DistanceX { get; set; } 
        public double DistanceY { get; set; } 

        public List<GroupedNode> Nodes { get; set; } = new List<GroupedNode>();

        public StructureGroup() { }

        public StructureGroup(string name)
        {
            Name = name;
        }
    }

    public class GroupedNode
    {
        public GroupedNode()
        {

        }

        public GroupedNode(ReactionData originalData, Quadrant assignedQuadrant)
        {
            OriginalData = originalData;
            AssignedQuadrant = assignedQuadrant;
        }

        public ReactionData OriginalData { get; set; } 
        public Quadrant AssignedQuadrant { get; set; }  
    }
}

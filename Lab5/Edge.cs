using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    internal class Edge
    {
        public Node first;
        public Node second;
        float length;

        public Edge(Node first, Node second)
        {
            this.first = first;
            first.edges.Add(this);
            this.second = second;
            second.edges.Add(this);
            length = (first.position - second.position).Length();
        }

        public void AdjustLength()
        {
            var delta = second.position - first.position;
            float currentLength = delta.Length();

            float difference = currentLength - length;
            var correction = delta / currentLength * (difference / 2f);

            if (!first.isFixed)
            {
                first.position += correction;
            }
            else
            {
                correction *= 2;
            }
            if (!second.isFixed)
                second.position -= correction;
        }
    }
}

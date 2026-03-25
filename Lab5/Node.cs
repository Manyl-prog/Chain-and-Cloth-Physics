using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    internal class Node
    {
        public Vector2 position { get; set; }
        public Vector2 previousPosition;
        Vector2 velocity;
        public bool isFixed { get; set; }
        public List<Edge> edges;

        public Node(Vector2 position, bool isFixed)
        {
            this.position = position;
            previousPosition = position;
            this.isFixed = isFixed;
            edges = new List<Edge>();
        }

        public void ApplyVerlet(float acceleration, float dt)
        {
            if (isFixed) return;

            Vector2 temp = position;

            position += (position - previousPosition) + new Vector2(0, acceleration) * dt * dt;

            previousPosition = temp;
        }

    }
}

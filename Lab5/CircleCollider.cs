using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    internal class CircleCollider
    {
        public Vector2 center;
        public float radius;

        public CircleCollider(Vector2 center, float radius)
        {
            this.center = center;
            this.radius = radius;
        }

        public void ResolveCollision(Node node)
        {
            if (node.isFixed) return;

            Vector2 toNode = node.position - center;
            float dist = toNode.Length();

            if (dist < radius && dist > 0.001f)
            {
                Vector2 normal = toNode / dist;
                node.position = center + normal * radius;

                node.previousPosition = node.position;
            }
        }

        public void Draw(Graphics g)
        {
            float r2 = radius * 2;
            g.DrawEllipse(Pens.Green, center.X - radius, center.Y - radius, r2, r2);
        }
    }

}

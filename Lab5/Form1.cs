using System.Numerics;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace Lab5
{
    public partial class Form1 : Form
    {
        Timer timer = new Timer();

        List<Edge> edges = new List<Edge>();
        List<Node> nodes = new List<Node>();

        CircleCollider collider = new CircleCollider(new Vector2(750, 450 + 900), 160f);

        float gravity = .01f;

        public Form1()
        {
            InitializeComponent();

            FormBorderStyle = FormBorderStyle.FixedSingle; // фиксированный размер
            MaximizeBox = false;
            MinimizeBox = false;

            DoubleBuffered = true; // чтобы не мигало при перерисовке

            BackColor = Color.Black;

            timer.Interval = 16; // ~60 FPS
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        void GenerateChain(int len, float spacing, Vector2 origin)
        {
            nodes.Clear();
            edges.Clear();

            var prevNode = new Node(origin, true);
            nodes.Add(prevNode);
            for (int i = 1; i < len; i++)
            {
                var position = origin + new Vector2(spacing * i, 0);
                var node = new Node(position, false);
                var edge = new Edge(prevNode, node);
                nodes.Add(node);
                edges.Add(edge);
                prevNode = node;
            }
        }

        void GenerateCloth(int cols, int rows, float spacing, Vector2 origin)
        {
            nodes.Clear();
            edges.Clear();

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    Vector2 pos = origin + new Vector2(x, y) * spacing;
                    bool isFixed = y == 0;
                    Node node = new Node(pos, isFixed);
                    nodes.Add(node);
                }
            }

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    int index = y * cols + x;
                    Node current = nodes[index];

                    // ѕравый сосед
                    if (x < cols - 1)
                    {
                        Node right = nodes[index + 1];
                        edges.Add(new Edge(current, right));
                    }

                    // Ќижний сосед
                    if (y < rows - 1)
                    {
                        Node down = nodes[index + cols];
                        edges.Add(new Edge(current, down));
                    }
                }
            }
        }


        private void Timer_Tick(object sender, EventArgs e)
        {
            foreach (var node in nodes)
                node.ApplyVerlet(gravity, timer.Interval);



            for (int i = 0; i < 20; i++)
            {
                foreach (var edge in edges)
                    edge.AdjustLength();
                foreach (var node in nodes)
                    collider.ResolveCollision(node);
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            var g = e.Graphics;

            DrawEdges(g);
            DrawNodes(g);
            collider.Draw(e.Graphics);

            /*string text = $"a = {a:0.00}\nb = {b:0.00}";
            using Font font = new Font("Consolas", 12);
            using Brush brush = new SolidBrush(Color.DarkGray);
            e.Graphics.DrawString(text, font, brush, 10, 10);*/
        }

        void DrawNodes(Graphics g)
        {
            var pen = new SolidBrush(Color.Gray);
            var marker = new SolidBrush(Color.Red);

            float dotSize = 10;

            foreach (var node in nodes)
            {
                var rect = new Rectangle((int)(node.position.X - dotSize), (int)(node.position.Y - dotSize),
                    (int)(dotSize * 2), (int)(dotSize * 2));
                g.FillEllipse(node.isFixed ? marker : pen, rect);
            }
        }

        void DrawEdges(Graphics g)
        {
            var pen = new Pen(Color.White, 5);

            foreach (var edge in edges)
            {
                var first = edge.first.position;
                var second = edge.second.position;
                g.DrawLine(pen, first.X, first.Y, second.X, second.Y);
            }
        }

        Node FindNearestNode(Vector2 pos)
        {
            Node nearestNode = null;
            float minDist = 40;

            foreach (var node in nodes)
            {
                float dist = (node.position - pos).Length();
                if (dist < minDist)
                {
                    minDist = dist;
                    nearestNode = node;
                }
            }

            return nearestNode;
        }

        bool isDragging = false;
        Node grabbedNode = null;
        bool wasFixedBeforeGrab = false;

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            isDragging = true;
            var cursor = new Vector2(e.Location.X, e.Location.Y);

            var node = FindNearestNode(cursor);
            if (node != null)
            {
                if (e.Button == MouseButtons.Right)
                {
                    node.isFixed = !node.isFixed;
                    return;
                }

                grabbedNode = FindNearestNode(cursor);
                wasFixedBeforeGrab = grabbedNode.isFixed;
                grabbedNode.isFixed = true;
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging && grabbedNode != null)
            {
                var cursor = new Vector2(e.Location.X, e.Location.Y);
                grabbedNode.position = cursor;
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
            if (grabbedNode != null)
            {
                grabbedNode.isFixed = wasFixedBeforeGrab;
                grabbedNode.previousPosition = grabbedNode.position;
                grabbedNode = null;
            }
        }

        private void ChainBtn_Click(object sender, EventArgs e)
        {
            GenerateChain(15, 50, new Vector2(750, 80));
        }

        private void ClothBtn_Click(object sender, EventArgs e)
        {
            GenerateCloth(59, 30, 25, new Vector2(30, 30));
        }

        private void ColliderBtn_Click(object sender, EventArgs e)
        {
            collider.center = new Vector2(750, 450);
        }

        private void ColliderOffBtn_Click(object sender, EventArgs e)
        {
            collider.center = new Vector2(750, 450+900);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.G:
                    gravity = (gravity == .01f) ? 0f : .01f;
                    break;
            }
        }
    }
}

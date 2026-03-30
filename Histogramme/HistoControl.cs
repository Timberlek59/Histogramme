using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Histogramme
{
    public partial class HistoControl : UserControl
    {
        public List<HistoPoint> DataSource { get; set; } = new List<HistoPoint>();
        public int MinX { get; set; }
        public int MaxX { get; set; }
        public int MinY { get; set; } = -100;
        public int MaxY { get; set; } = 100;
        public Color Trait { get; set; } = Color.Blue;
        public HistoControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            if (DataSource == null || DataSource.Count < 2 || MaxX == MinX || MaxY == MinY) return;

            using (Pen styloHistogramme = new Pen(Trait, 2))
            using (Pen styloAxe = new Pen(Color.Red, 1))
            {
                Point Transformer(int x, int y)
                {
                    float echelleX = (float)this.Width / (MaxX - MinX);
                    float echelleY = (float)this.Height / (MaxY - MinY);

                    int px = (int)((x - MinX) * echelleX);
                    int py = (int)(this.Height - ((y - MinY) * echelleY));

                    return new Point(px, py);
                }

                Point pZeroGauche = Transformer(MinX, 0);
                Point pZeroDroite = Transformer(MaxX, 0);
                g.DrawLine(styloAxe, pZeroGauche, pZeroDroite);

                for (int i = 0; i < DataSource.Count - 1; i++)
                {
                    HistoPoint actuel = DataSource[i];
                    HistoPoint suivant = DataSource[i + 1];

                    Point ptA = Transformer(actuel.X, actuel.Y);
                    Point ptB = Transformer(suivant.X, suivant.Y);

                    g.DrawLine(styloHistogramme, ptA.X, ptA.Y, ptB.X, ptA.Y);
                    g.DrawLine(styloHistogramme, ptB.X, ptA.Y, ptB.X, ptB.Y);
                }
            }
        }
    }
}

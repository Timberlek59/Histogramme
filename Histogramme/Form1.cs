using System.Collections;

namespace Histogramme
{
    public partial class EcranHistogramme : Form
    {
        private ArrayList alData = new ArrayList();
        private Random rnd = new Random();
        public EcranHistogramme()
        {
            InitializeComponent();
        }

        private void bCreer_Click(object sender, EventArgs e)
        {
            alData.Clear();
            lbMonPoint.Items.Clear();

            int nbPoints = rnd.Next(5, 15);
            int dernierX = 0;

            for (int i = 0; i < nbPoints; i++)
            {
                dernierX += rnd.Next(5, 30);
                int nouveauY = rnd.Next(-100, 101);

                MonPoint p = new MonPoint(dernierX, nouveauY);

                alData.Add(p);
                lbMonPoint.Items.Add(p);
            }
        }

        private void bDessiner_Click(object sender, EventArgs e)
        {
            pDessin.Invalidate();
        }

        private void pDessin_Paint(object sender, PaintEventArgs e)
        {
            if (alData.Count < 2) return;

            Graphics g = e.Graphics;
            Pen styloBleu = new Pen(Color.Blue, 2);
            Pen styloRouge = new Pen(Color.Red, 1);

            int minX = ((MonPoint)alData[0]).X;
            int maxX = ((MonPoint)alData[alData.Count - 1]).X;
            int minY = -100;
            int maxY = 100;

            Point Transformer(int x, int y)
            {
                int px = (x - minX) * pDessin.Width / (maxX - minY);
                int py = pDessin.Height - ((y - minY) * pDessin.Height / (maxY - minY));
                return new Point(px, py);
            }

            Point zeroGauche = Transformer(minX, 0);
            Point zeroDroite = Transformer(maxX, 0);
            g.DrawLine(styloRouge, zeroGauche, zeroDroite);

            for (int i = 0; i < alData.Count - 1; i++)
            {
                MonPoint p1 = (MonPoint)alData[i];
                MonPoint p2 = (MonPoint)alData[i + 1];

                Point pt1 = Transformer(p1.X, p1.Y);
                Point pt2 = Transformer(p2.X, p2.Y);

                g.DrawLine(styloBleu, pt1.X, pt1.Y, pt2.X, pt1.Y);
                g.DrawLine(styloBleu, pt2.X, pt1.Y, pt2.X, pt2.Y);
            }
        }
    }
}

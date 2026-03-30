using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Histogramme
{
    public class HistoPoint
    {
        public int X {  get; set; }
        public int Y { get; set; }

        public HistoPoint(int x, int y)
        {
            X = x;
            Y = y;
        }
    }
}

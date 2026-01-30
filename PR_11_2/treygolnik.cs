using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR_11_2
{
    public class treygolnik
    {
        public double X, Y, Width, Height;

        public treygolnik(double x, double y, double w, double h)
        {
            X = x; Y = y; Width = w; Height = h;
        }

      
        public static treygolnik GetBig(treygolnik a, treygolnik b)
        {
            double x = Math.Min(a.X, b.X);
            double y = Math.Min(a.Y, b.Y);
            double w = Math.Max(a.X + a.Width, b.X + b.Width) - x;
            double h = Math.Max(a.Y + a.Height, b.Y + b.Height) - y;
            return new treygolnik(x, y, w, h);
        }

  
        public static treygolnik GetSmall(treygolnik a, treygolnik b)
        {
            double x1 = Math.Max(a.X, b.X);
            double y1 = Math.Max(a.Y, b.Y);
            double x2 = Math.Min(a.X + a.Width, b.X + b.Width);
            double y2 = Math.Min(a.Y + a.Height, b.Y + b.Height);

            if (x2 > x1 && y2 > y1)
                return new treygolnik(x1, y1, x2 - x1, y2 - y1);

            return null;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulator
{
    public class InertiaModel
    {
        public double Weight { get; set; }
        public double L { get; set; }
        public bool IsDynamic { get; set; }
        public double I { get; private set; } 
        public double CurrentR { get; private set; }

        public InertiaModel(double weight, double l, bool isDynamic)
        {
            Weight = weight;
            L = l;
            IsDynamic = isDynamic;
            Calculate(0);
        }

        public double Calculate( double currentAltAngle)
        {
            if (IsDynamic)
            {
                double altRad = currentAltAngle * (Math.PI / 180.0);  // Convert to Radian
                CurrentR = L * Math.Cos(altRad); 
            }
            else
            {
                CurrentR = L;
            }
            I = Weight * Math.Pow(CurrentR, 2);
            return I;
        }
    }
}

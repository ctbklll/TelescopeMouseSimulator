using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulator
{
    public class SensorNoise
    {
        private static Random random = new Random();
        //public Random random;
        public double minstdDev { get; set; } 
        public double maxstdDev { get; set; } 
        public double ActualNoise { get; private set; }

        public SensorNoise(double defaultMinStd, double defaultMaxStd)
        {
            random = new Random();
            minstdDev =  defaultMinStd;
            maxstdDev = defaultMaxStd;
        }
         
        public double Noise()
        {
            if (random == null) random = new Random();

            double stdDev = minstdDev + random.NextDouble() * (maxstdDev - minstdDev); //random min-max stdDev    -> Interpolation (การประมาณค่าในช่วง)
            double u1 = 1.0 - random.NextDouble();
            double u2 = 1.0 - random.NextDouble();

            double randStdNormal = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);  //เเปลงตัวเลข Uniform เป็น Gaussian (ทฤษฎี Box-Muller)

            ActualNoise = randStdNormal * stdDev;
            return ActualNoise;

        }
    }
}

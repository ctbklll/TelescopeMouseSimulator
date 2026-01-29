using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulator
{
    public class FrictionModel
    {
        public double StaticFriction { get; set; }
        public double KineticFriction { get; set; }  
        public double CutOffSpeed { get; set; } //ค่าความเร็วตํ่าสุดที่ถือว่าเคลื่อนที่

        public FrictionModel(double staticF, double kineticF, double cutoff)
        {
            StaticFriction = staticF;
            KineticFriction = kineticF;
            CutOffSpeed = cutoff;
        }

        public double CalculateFriction(double Torque, double Velocity)
        {
            double netTorque = 0;
            //Static Friction
            if (Math.Abs(Velocity) < CutOffSpeed)
            {
                if (Math.Abs(Torque) <= StaticFriction)
                {
                    return Torque;
                }
                else
                {
                    return Math.Sign(Torque) * KineticFriction;
                }
            }
            //Kinetic Friction
            else
            {
                    return Math.Sign(Velocity) * KineticFriction;
            }
        }
    }
}

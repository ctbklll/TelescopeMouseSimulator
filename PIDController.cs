using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulator
{
    public class PIDController
    {
        public double Kp { get; set; }
        public double Ki { get; set; }
        public double Kd { get; set; }

        private double _previousError = 0;
        private double _integral = 0;
        public double output ;

        public PIDController (double p , double i , double d)
        {
            Kp = p; 
            Ki = i;
            Kd = d;
        }
        public double Calculate (double setpoint , double actualValue, double dt)
        {
            double error = setpoint - actualValue;

            //P-Term
            double pTerm = Kp * error;

            //I-Term
            _integral += error * dt;
            double iTerm = Ki * _integral;

            //D-Term
            double derivative = (error - _previousError) / dt;
            double dTerm = Kd * derivative;

            _previousError = error;

            output = pTerm + iTerm + dTerm;
            return output;
        }
        public void Reset()
        {
            _previousError = 0;
            _integral = 0;
            output = 0;
        }


    }
}

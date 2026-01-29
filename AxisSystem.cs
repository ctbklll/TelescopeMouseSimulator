using Microsoft.VisualBasic.Logging;
using OxyPlot.Series;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Simulator
{

    public class AxisSystem
    {
        public event Action OnSimulationUpdate;
        public PIDController PIDpos { get; private set; }
        public PIDController PIDVel { get; private set; }
        public SensorNoise MyNoise { get; set; }
        public Filter.IFilter MyFilter { get; set; }
        public InertiaModel MyInertia { get; set; }
        public FrictionModel MyFriction { get; set; }
        public event Action OnAutoStop;

        //MSE Method
        private Queue<double> errorHistory = new Queue<double>();
        public int ErrorSize { get; set; } = 20; 
        public double StopThreshold { get; set; } = 0.1; 

        //Enums 
        public enum ControlMode { Position, Velocity }

        public ControlMode currentMode { get; set; } = ControlMode.Position;

        //bool
        public bool isGoto { get; set; } = false;
        public bool isFirstLoop { get; private set; } = true;
        public bool isFirstFilterLoop { get; set; } = true;

        //Time
        private System.Windows.Forms.Timer simTimer;
        public double dt { get; private set; } = 0;
        public double CurrentTime { get; private set; } = 0;

        //Actual
        public double ActualPosition { get; private set; } = 0;
        public double CurrentPosition { get; private set; } = 0;
        public double ActualVelocity { get; private set; } = 0;
        public double ActualAcceleration { get; private set; } = 0;
        public double ActualVelocityFilter { get; private set; } = 0;
        public double OutputPID { get; set; } = 0;
        public double filterValue { get; private set; } = 0;
        public double oldFilterValue { get; private set; } = 0;
        public double currentInertia { get; private set; } = 0;

        //Setpoint
        public double SetpointPosition { get; set; } // 100;
        public double SetpointVelocity { get; set; } // 10;

        //Min-Max
        public double MaxTorque { get; set; } //1000;
        public double MaxVelocity { get; set; }  //10;
        public double MinMovingVelocity { get; set; } //-10
        public double MaxPositionLimit { get; set; }  //360;
        public double MinPositionLimit { get; set; } //-360;
        public double MaxAcceleration { get; set; }  // 1000;
        public double PositionLimitMargin { get; set; } // 0.1;

        //Factor
        public double CurrentAltAngleForAz { get; set; } = 0;
        public double DampingFactor { get; set; }

        public AxisSystem(
            double kpPos, double kiPos, double kdPos,
            double kpVel, double kiVel, double kdVel,
            double damping,
            double maxTorque = 1000.0,
            double maxVel = 10.0,
            double minVel = -10.0,
            double maxPos = 360.0,
            double minPos = -10.0,
            double setpointPos = 100.0,
            double setpointVel = 10.0,
            double limitMargin = 0.1,
            double maxAcc = 1000.0,
            double staticF = 1.5,
            double kineticF = 1.0,
            double velThreshold = 0.01,
            double weight = 100.0,
            double l = 0.4,
            bool isDynamicInertia = false
            )
        {
            PIDpos = new PIDController(kpPos, kiPos, kdPos);
            PIDVel = new PIDController(kpVel, kiVel, kdVel);
            MyInertia = new InertiaModel(weight, l, isDynamicInertia);
            MyFriction = new FrictionModel(staticF, kineticF, velThreshold);

            this.DampingFactor = damping;
            this.MaxTorque = maxTorque;
            this.MaxVelocity = maxVel;
            this.MaxPositionLimit = maxPos;
            this.MinPositionLimit = minPos;
            this.SetpointPosition = setpointPos;
            this.SetpointVelocity = setpointVel;
            this.PositionLimitMargin = limitMargin;
            this.MaxAcceleration = maxAcc;
            this.MinMovingVelocity = minVel;

            MyFilter = null;
            simTimer = new System.Windows.Forms.Timer();
            simTimer.Interval = 100;
            simTimer.Tick += Timer_Tick;
        }

        public void Start()
        {
            simTimer.Start();
        }

        public void Stop()
        {
            simTimer.Stop();
        }

        public void SetTimerInterval(int interval)
        {
            if (interval >= 10)  
            {
                simTimer.Interval = interval;
            }
        }

        public int GetTimerInterval()
        {
            return simTimer.Interval;
        }

        public void ResetSystem()
        {
            PIDpos.Reset();
            PIDVel.Reset();
            isFirstLoop = true;
            isFirstFilterLoop = true;
            ActualVelocity = 0;
            ActualAcceleration = 0;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            dt = simTimer.Interval / 1000.0;
            CurrentTime += dt;

            UpdatePhysics();

            OnSimulationUpdate?.Invoke();
        }

        private void UpdatePhysics()
        {
            double oldPosition = CurrentPosition;

            //Sim Position & Velocity
            CurrentPosition = ActualPosition + MyNoise.Noise();
            ActualVelocity = 0;
            if (dt > 0)
            {
                ActualVelocity = (CurrentPosition - oldPosition) / dt;
            }

            //Filter
            filterValue = CurrentPosition;

            if (MyFilter != null)
            {
                filterValue = MyFilter.Process(CurrentPosition);
                if (isFirstFilterLoop)
                {
                    oldFilterValue = filterValue;
                    ActualVelocityFilter = ActualVelocity;
                    isFirstFilterLoop = false;
                }
                else
                {
                    ActualVelocityFilter = (filterValue - oldFilterValue) / dt;
                }
            }
            else
            {
                filterValue = CurrentPosition;
                ActualVelocityFilter = ActualVelocity;
            }

            oldFilterValue = filterValue;

            currentInertia = MyInertia.Calculate(CurrentAltAngleForAz);

            //Goto
            if (isGoto == true)
            {
                // --- MSE Auto-Stop Logic ---
                double positionError = SetpointPosition - filterValue; //Degrees
                double errorArcSec = positionError * 3600;  //Arcsec
                errorHistory.Enqueue(Math.Pow(errorArcSec, 2));   
                if (errorHistory.Count > ErrorSize)
                {
                    errorHistory.Dequeue();
                }
                if (errorHistory.Count == ErrorSize && currentMode == ControlMode.Position)
                {
                    {
                        double mse = errorHistory.Average();
                        if (mse < StopThreshold)
                        {
                            isGoto = false;
                            errorHistory.Clear();
                            ActualAcceleration = 0;
                            ActualVelocity = 0;
                            OnAutoStop?.Invoke();
                            return;
                        }
                    }
                }

                    double TargetVal;

                if (currentMode == ControlMode.Position)
                {
                    TargetVal = PIDpos.Calculate(SetpointPosition, filterValue, dt);
                    TargetVal = Math.Max(-MaxVelocity, Math.Min(MaxVelocity, TargetVal));
                }
                else
                {
                    TargetVal = SetpointVelocity;
                }

                OutputPID = PIDVel.Calculate(TargetVal, ActualVelocityFilter, dt);
                OutputPID = Math.Max(-MaxTorque, Math.Min(MaxTorque, OutputPID));

                //Inertia
                currentInertia = Math.Max(currentInertia, 1.0);

                //Acceleration
                ActualAcceleration = OutputPID / currentInertia;
                ActualAcceleration = Math.Max(-MaxAcceleration, Math.Min(MaxAcceleration, ActualAcceleration));

                //Velocity
                ActualVelocityFilter = (ActualVelocityFilter * DampingFactor) + (ActualAcceleration * dt);
                ActualVelocityFilter = Math.Max(-MaxVelocity, Math.Min(MaxVelocity, ActualVelocityFilter));

                //Position
                ActualPosition = ActualPosition + (ActualVelocityFilter * dt);

                double upperLimit = MaxPositionLimit - PositionLimitMargin;
                double lowerLimit = MinPositionLimit + PositionLimitMargin;

                if (ActualPosition > upperLimit) ActualPosition = upperLimit;
                if (ActualPosition < lowerLimit) ActualPosition = lowerLimit;
            }
            else
            {
                ActualAcceleration = 0;
            } 

        }
    }
}

using Guna.UI2.WinForms;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using static Simulator.Filter;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Simulator
{
    public partial class Form1 : Form
    {
        AppSettings currentSettings;
        Guna.UI2.WinForms.Guna2Elipse myTabElipse;
        Guna.UI2.WinForms.Guna2Elipse myTabElipse2;
        SensorNoise myNoiseAz;
        SensorNoise myNoiseAlt;

        AxisSystem az;
        AxisSystem alt;

        Filter.IFilter myFilterAz;
        Filter.IFilter myFilterAlt;

        private string _tempValueBeforeEdit = "";
        private Guna.UI2.WinForms.Guna2MessageDialog myMsgBox;

        int maxpointsAz = 200;
        int maxpointsAlt = 200;

        int activeSelection1 = 0;
        int activeSelection2 = 0;

        int activeSelection1Alt = 0;
        int activeSelection2Alt = 0;

        //History for Plot Az
        List<DataPoint> h_ActualPosition = new List<DataPoint>();
        List<DataPoint> h_ActualVelocity = new List<DataPoint>();
        List<DataPoint> h_FilterPosition = new List<DataPoint>();
        List<DataPoint> h_FilterVelocity = new List<DataPoint>();
        List<DataPoint> h_Setpoint = new List<DataPoint>();
        List<DataPoint> h_SetpointVelocity = new List<DataPoint>();

        //History for Plot Alt
        List<DataPoint> h_ActualPositionAlt = new List<DataPoint>();
        List<DataPoint> h_ActualVelocityAlt = new List<DataPoint>();
        List<DataPoint> h_FilterPositionAlt = new List<DataPoint>();
        List<DataPoint> h_FilterVelocityAlt = new List<DataPoint>();
        List<DataPoint> h_SetpointAlt = new List<DataPoint>();
        List<DataPoint> h_SetpointVelocityAlt = new List<DataPoint>();

        PlotModel plotModelA;
        LineSeries seriesA;
        LineSeries seriesA2;

        PlotModel plotModelB;
        LineSeries seriesB;
        LineSeries seriesB2;

        public Form1()
        {
            InitializeComponent();
            InitPlot();
            currentSettings = ConfigManager.Load();

            var azCfg = currentSettings.Azimuth;

            myNoiseAz = new SensorNoise(azCfg.minStdDev, azCfg.maxStdDev);

            az = CreateAxisFromConfig(azCfg);
            az.MyNoise = myNoiseAz;

            myMsgBox = new Guna.UI2.WinForms.Guna2MessageDialog();
            myMsgBox.Parent = this;
            myMsgBox.Style = Guna.UI2.WinForms.MessageDialogStyle.Light;
            myMsgBox.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;

            myMsgBox.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
            myMsgBox.Caption = "Input Suggestion";

            // =========================================================
            //Azimuth
            // =========================================================
            maxpointsAz = azCfg.MaxPoints;
            txtMaxPoints.Text = maxpointsAz.ToString();
            txtActualPosiition.Text = az.filterValue.ToString("F6");
            txtActualVelocity.Text = az.ActualVelocityFilter.ToString("F6");
            txtActualNoise.Text = "0.000000";
            txtmaxStdDev.Text = myNoiseAz.maxstdDev.ToString("F6");
            txtMinStdDev.Text = myNoiseAz.minstdDev.ToString("F6");
            txtdata.Text = "0.000000";
            txtVelocityFilterData.Text = az.ActualVelocityFilter.ToString("F6");
            txtWindowSize.Text = azCfg.Windowsize.ToString();
            txtAlpha.Text = azCfg.Alpha.ToString("F6");
            txtQ.Text = azCfg.Q.ToString("F6");
            txtR.Text = azCfg.R.ToString("F6");
            txtOutputPID.Text = az.OutputPID.ToString("F6");
            txttunningOutputPID.Text = az.OutputPID.ToString("F6");
            txtActualAcceleration.Text = az.ActualAcceleration.ToString("F6");
            txtSetpointPosition.Text = az.SetpointPosition.ToString("F6");
            txtSetpointVelocity.Text = az.SetpointVelocity.ToString("F6");
            txtMaxVelocity.Text = az.MaxVelocity.ToString("F6");
            txtMaxTorque.Text = az.MaxTorque.ToString("F6");
            txtInertia.Text = az.MyInertia.I.ToString("F6");
            txtDamping.Text = az.DampingFactor.ToString("F6");
            txtMaxPositionLimit.Text = az.MaxPositionLimit.ToString("F6");
            txtMinPositionLimit.Text = az.MinPositionLimit.ToString("F6");
            txtMaxAcceleration.Text = az.MaxAcceleration.ToString("F6");
            txtMinMovingVelocity.Text = az.MinMovingVelocity.ToString("F6");
            txtPositionKp.Text = az.PIDpos.Kp.ToString("F6");
            txtPositionKi.Text = az.PIDpos.Ki.ToString("F6");
            txtPositionKd.Text = az.PIDpos.Kd.ToString("F6");
            txtVelocityKp.Text = az.PIDVel.Kp.ToString("F6");
            txtVelocityKi.Text = az.PIDVel.Ki.ToString("F6");
            txtVelocityKd.Text = az.PIDVel.Kd.ToString("F6");
            txtPositionLimitMargin.Text = az.PositionLimitMargin.ToString("F6");
            txtTimeloop.Text = az.GetTimerInterval().ToString();
            txtStaticF.Text = az.MyFriction.StaticFriction.ToString("F6");
            txtKineticF.Text = az.MyFriction.KineticFriction.ToString("F6");
            txtCutoffspeed.Text = az.MyFriction.CutOffSpeed.ToString("F6");
            txtMassAz.Text = az.MyInertia.Weight.ToString("F6");
            txtlAz.Text = az.MyInertia.L.ToString("F6");

            guna2ComboBox1.SelectedIndex = 0;

            ComboboxPIDMode.SelectedIndex = 0;

            //Line1 
            ComboboxLine1.SelectedIndex = 0;
            activeSelection1 = 0;

            //Line2
            ComboboxLine2.SelectedIndex = 2;
            activeSelection2 = 2;

            az.OnAutoStop += Az_OnAutoStop;
            az.OnSimulationUpdate += UpdateUIAz;
            az.Start();

            // =========================================================
            //Altitude
            // =========================================================

            var altCfg = currentSettings.Altitude;
            myNoiseAlt = new SensorNoise(altCfg.minStdDev, altCfg.maxStdDev);
            alt = CreateAxisFromConfig(altCfg);
            alt.MyNoise = myNoiseAlt;

            az.MyInertia.IsDynamic = true;
            alt.MyInertia.IsDynamic = false;

            az.CurrentAltAngleForAz = alt.filterValue;
            az.MyInertia.Calculate(az.CurrentAltAngleForAz);
            alt.MyInertia.Calculate(0);

            maxpointsAlt = altCfg.MaxPoints;
            txtMaxPointAlt.Text = maxpointsAlt.ToString();
            txtSetpointPositionAlt.Text = alt.SetpointPosition.ToString("F6");
            txtSetpointVelocityAlt.Text = alt.SetpointVelocity.ToString("F6");
            txtActualPositionAlt.Text = alt.CurrentPosition.ToString("F6");
            txtActualNoiseAlt.Text = myNoiseAlt.ActualNoise.ToString("F6");
            txtActualVelocityAlt.Text = alt.ActualVelocityFilter.ToString("F6");
            txtFilteredPositionAlt.Text = alt.filterValue.ToString("F6");
            txtFilteredVelocityAlt.Text = alt.ActualVelocityFilter.ToString("F6");
            txtOutputPIDAlt.Text = alt.OutputPID.ToString("F6");
            txttunningOutputPIDAlt.Text = alt.OutputPID.ToString("F6");
            txtMinStdDevAlt.Text = myNoiseAlt.minstdDev.ToString("F6");
            txtMaxStdDevAlt.Text = myNoiseAlt.maxstdDev.ToString("F6");
            txtPosLimitAlt.Text = alt.PositionLimitMargin.ToString("F6");
            txtMaxPosAlt.Text = alt.MaxPositionLimit.ToString("F6");
            txtMinPosAlt.Text = alt.MinPositionLimit.ToString("F6");
            txtMaxVelAlt.Text = alt.MaxVelocity.ToString("F6");
            txtDampingAlt.Text = alt.DampingFactor.ToString("F6");
            txtMaxTorqueAlt.Text = alt.MaxTorque.ToString("F6");
            txtActualAccelerationAlt.Text = alt.ActualAcceleration.ToString("F6");
            txtMaxAccAlt.Text = alt.MaxAcceleration.ToString("F6");
            txtMinMovingVelocityAlt.Text = alt.MinMovingVelocity.ToString("F6");
            txtWindowSizeAlt.Text = altCfg.Windowsize.ToString();
            txtAlphaAlt.Text = altCfg.Alpha.ToString("F6");
            txtQAlt.Text = altCfg.Q.ToString("F6");
            txtRAlt.Text = altCfg.R.ToString("F6");
            txtKpPosAlt.Text = alt.PIDpos.Kp.ToString("F6");
            txtKiPosAlt.Text = alt.PIDpos.Ki.ToString("F6");
            txtKdPosAlt.Text = alt.PIDpos.Kd.ToString("F6");
            txtKpVelAlt.Text = alt.PIDVel.Kp.ToString("F6");
            txtKiVelAlt.Text = alt.PIDVel.Ki.ToString("F6");
            txtKdVelAlt.Text = alt.PIDVel.Kd.ToString("F6");
            txtStaticFAlt.Text = alt.MyFriction.StaticFriction.ToString("F6");
            txtKineticFAlt.Text = alt.MyFriction.KineticFriction.ToString("F6");
            txtCutoffspeedAlt.Text = alt.MyFriction.CutOffSpeed.ToString("F6");
            txtMassAlt.Text = alt.MyInertia.Weight.ToString("F6");
            txtlAlt.Text = alt.MyInertia.L.ToString("F6");
            Inertia.Text = alt.MyInertia.I.ToString("F6");
            txtMaxLoopAlt.Text = alt.GetTimerInterval().ToString();
            guna2ComboBox5.SelectedIndex = 0;


            ComboboxPIDModeAlt.SelectedIndex = 0;
            //Line 1 
            ComboboxLine1Alt.SelectedIndex = 0;
            ComboboxLine2Alt.SelectedIndex = 2;

            alt.OnAutoStop += Alt_OnAutoStop;
            alt.OnSimulationUpdate += UpdateUIAlt;
            alt.Start();
        }

        private AxisSystem CreateAxisFromConfig(AxisConfig cfg)
        {
            return new AxisSystem(
                cfg.KpPos,
                cfg.KiPos,
                cfg.KdPos,
                cfg.KpVel,
                cfg.KiVel,
                cfg.KdVel,
                cfg.Damping,
                cfg.MaxTorque,
                cfg.MaxVel,
                cfg.MinVel,
                cfg.MaxPos,
                cfg.MinPos,
                cfg.SetpointPos,
                cfg.SetpointVel,
                cfg.LimitMargin,
                cfg.MaxAcc,
                //cfg.MaxPoints,
                //cfg.Windowsize,
                //cfg.Alpha,
                //cfg.Q,
                //cfg.R
                cfg.staticF,      // Static Friction
                cfg.kineticF,      // Kinetic Friction
                cfg.velThreshold,
                cfg.weight,
                cfg.l
            );
        }

        private void SaveConfigurationToFile()
        {
            UpdateParametersAz();
            UpdateParametersAlt();

            var newSettings = new AppSettings();

            newSettings.Azimuth = new AxisConfig
            {
                KpPos = az.PIDpos.Kp,
                KiPos = az.PIDpos.Ki,
                KdPos = az.PIDpos.Kd,
                KpVel = az.PIDVel.Kp,
                KiVel = az.PIDVel.Ki,
                KdVel = az.PIDVel.Kd,
                Damping = az.DampingFactor,
                MaxTorque = az.MaxTorque,
                MaxVel = az.MaxVelocity,
                MinVel = az.MinMovingVelocity,
                MaxPos = az.MaxPositionLimit,
                MinPos = az.MinPositionLimit,
                SetpointPos = az.SetpointPosition,
                SetpointVel = az.SetpointVelocity,
                LimitMargin = az.PositionLimitMargin,
                MaxAcc = az.MaxAcceleration,
                minStdDev = myNoiseAz.minstdDev,
                maxStdDev = myNoiseAz.maxstdDev,
                MaxPoints = maxpointsAz,
                Windowsize = int.Parse(txtWindowSize.Text),
                Alpha = double.Parse(txtAlpha.Text),
                Q = double.Parse(txtQ.Text),
                R = double.Parse(txtR.Text),
                staticF = az.MyFriction.StaticFriction,
                kineticF = az.MyFriction.KineticFriction,
                velThreshold = az.MyFriction.CutOffSpeed,
                weight = az.MyInertia.Weight,
                l = az.MyInertia.L,
            };

            newSettings.Altitude = new AxisConfig
            {
                //PID pos
                KpPos = double.Parse(txtKpPosAlt.Text),
                KiPos = double.Parse(txtKiPosAlt.Text),
                KdPos = double.Parse(txtKdPosAlt.Text),
                //PID vel
                KpVel = double.Parse(txtKpVelAlt.Text),
                KiVel = double.Parse(txtKiVelAlt.Text),
                KdVel = double.Parse(txtKdVelAlt.Text),

                //MinMax
                MaxTorque = alt.MaxTorque,
                MaxVel = alt.MaxVelocity,
                MinVel = alt.MinMovingVelocity,
                MaxPos = alt.MaxPositionLimit,
                MinPos = alt.MinPositionLimit,
                LimitMargin = alt.PositionLimitMargin,
                MaxAcc = alt.MaxAcceleration,

                //Setpoint
                SetpointPos = double.Parse(txtSetpointPositionAlt.Text),
                SetpointVel = double.Parse(txtSetpointVelocityAlt.Text),

                //Noise
                minStdDev = myNoiseAlt.minstdDev,
                maxStdDev = myNoiseAlt.maxstdDev,

                MaxPoints = maxpointsAlt,

                //Filter
                Windowsize = int.Parse(txtWindowSizeAlt.Text),
                Alpha = double.Parse(txtAlphaAlt.Text),
                Q = double.Parse(txtQAlt.Text),
                R = double.Parse(txtRAlt.Text),

                //Friction
                Damping = alt.DampingFactor,
                staticF = alt.MyFriction.StaticFriction,
                kineticF = alt.MyFriction.KineticFriction,
                velThreshold = alt.MyFriction.CutOffSpeed,
                weight = alt.MyInertia.Weight,
                l = alt.MyInertia.L,

            };

            ConfigManager.Save(newSettings);
        }

        private void InitPlot()
        {
            // =========================================================
            //Plot A (Azimuth)
            // =========================================================
            plotModelA = new PlotModel
            {
                Title = "Actual Azimuth",
                TitleFontSize = 14
            };

            seriesA = new LineSeries { Title = "Line 1", Color = OxyColors.Blue };
            seriesA2 = new LineSeries { Title = "Line 2", Color = OxyColors.Red };

            plotModelA.Series.Add(seriesA2);
            plotModelA.Series.Add(seriesA);

            plotModelA.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                StringFormat = "F4",
                MinorGridlineStyle = LineStyle.Dot,
                MajorGridlineColor = OxyColor.FromRgb(220, 220, 220),
                IsZoomEnabled = false,
                IsPanEnabled = false
            });

            plotModelA.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Elapsed Time (s)",
                MinorGridlineStyle = LineStyle.Dot,
                MajorGridlineColor = OxyColor.FromRgb(220, 220, 220),
                IsZoomEnabled = false,
                IsPanEnabled = false
            });

            plotView1.Model = plotModelA;

            // =========================================================
            //Plot B (Altitude)
            // =========================================================
            plotModelB = new PlotModel
            {
                Title = "Actual Altitude",
                TitleFontSize = 14
            };

            seriesB2 = new LineSeries
            {
                Title = "Line 1",
                Color = OxyColors.Red
            };

            seriesB = new LineSeries
            {
                Title = "Line 2",
                Color = OxyColors.Green,
            };

            plotModelB.Series.Add(seriesB2);
            plotModelB.Series.Add(seriesB);


            plotModelB.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                StringFormat = "F4",
                MinorGridlineStyle = LineStyle.Dot,
                MajorGridlineColor = OxyColor.FromRgb(220, 220, 220),
                IsZoomEnabled = false,
                IsPanEnabled = false
            });

            plotModelB.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Elapsed Time (s)",
                MinorGridlineStyle = LineStyle.Dot,
                MajorGridlineColor = OxyColor.FromRgb(220, 220, 220),
                IsZoomEnabled = false,
                IsPanEnabled = false
            });
            plotView2.Model = plotModelB;
        }

        private double GetValueBySelection(int index)
        {
            switch (index)
            {
                case 0: return az.filterValue;         //Actual Position
                case 1: return az.ActualVelocityFilter;          //Actual Velocity       
                case 2: return az.SetpointPosition;        //Setpoint Position
                case 3: return az.SetpointVelocity;

                default: return 0;
            }
        }
        private double GetValueBySelectionAlt(int index)
        {
            switch (index)
            {
                case 0: return alt.filterValue;         //Actual Position
                case 1: return alt.ActualVelocityFilter;          //Actual Velocity       
                case 2: return alt.SetpointPosition;        //Setpoint Position
                case 3: return alt.SetpointVelocity;

                default: return 0;
            }
        }

        private string GetTitleBySelection(int index)
        {
            switch (index)
            {
                case 0: return "Actual Position";
                case 1: return "Actual Velocity";
                case 2: return "Setpoint Position";
                case 3: return "Setpoint Velocity";
                case 4: return "None";
                default: return "";
            }
        }
        private void UpdateUIAz()
        {
            if (seriesA.Points.Count > maxpointsAz)
            {
                seriesA.Points.RemoveAt(0);
            }

            if (seriesA2.Points.Count > maxpointsAz)
            {
                seriesA2.Points.RemoveAt(0);
            }
            az.CurrentAltAngleForAz = alt.filterValue;
            az.MyInertia.Calculate(az.CurrentAltAngleForAz);

            h_FilterPosition.Clear();
            h_FilterPosition.AddRange(seriesA2.Points);
            // -------------------------------------------------------

            //history Az
            h_ActualPosition.Add(new DataPoint(az.CurrentTime, az.filterValue));
            h_ActualVelocity.Add(new DataPoint(az.CurrentTime, az.ActualVelocity));
            h_Setpoint.Add(new DataPoint(az.CurrentTime, az.SetpointPosition));
            h_SetpointVelocity.Add(new DataPoint(az.CurrentTime, az.SetpointVelocity));

            if (h_ActualPosition.Count > maxpointsAz) h_ActualPosition.RemoveAt(0);
            if (h_ActualVelocity.Count > maxpointsAz) h_ActualVelocity.RemoveAt(0);
            if (h_FilterPosition.Count > maxpointsAz) h_FilterPosition.RemoveAt(0);
            if (h_FilterVelocity.Count > maxpointsAz) h_FilterVelocity.RemoveAt(0);
            if (h_Setpoint.Count > maxpointsAz) h_Setpoint.RemoveAt(0);
            if (h_SetpointVelocity.Count > maxpointsAz) h_SetpointVelocity.RemoveAt(0);
            // -------------------------------------------------------

            //Line Az
            // Line 1 (seriesA)
            double val1 = GetValueBySelection(activeSelection1);
            seriesA.Points.Add(new DataPoint(az.CurrentTime, val1));
            seriesA.Title = GetTitleBySelection(activeSelection1);

            az.CurrentAltAngleForAz = alt.filterValue;

            if (seriesA.Points.Count > maxpointsAz) seriesA.Points.RemoveAt(0);

            // Line 2 (seriesA2)
            if (activeSelection2 == 4) //None
            {
                seriesA2.IsVisible = false;
            }
            else
            {
                if (activeSelection2 == 2 || activeSelection2 == 3)  //Setpoint 
                {
                    seriesA2.IsVisible = az.isGoto;
                }
                else
                {
                    seriesA2.IsVisible = true;
                }

                double value2 = GetValueBySelection(activeSelection2);
                seriesA2.Points.Add(new DataPoint(az.CurrentTime, value2));
                seriesA2.Title = GetTitleBySelection(activeSelection2);
                if (seriesA2.Points.Count > maxpointsAz) seriesA2.Points.RemoveAt(0);
                plotModelA.InvalidatePlot(true);

                txtActualPosiition.Text = az.filterValue.ToString("F6");
                txtActualVelocity.Text = az.ActualVelocity.ToString("F6");
                txtActualNoise.Text = myNoiseAz.ActualNoise.ToString("F6");
                txtActualAcceleration.Text = az.ActualAcceleration.ToString("F6");
                txtdata.Text = az.filterValue.ToString("F6");       //Filter Pos
                txtVelocityFilterData.Text = az.ActualVelocityFilter.ToString("F6");    //Filter Vel
                txtOutputPID.Text = az.OutputPID.ToString("F6");
                txttunningOutputPID.Text = az.OutputPID.ToString("F6");
                txtInertia.Text = az.currentInertia.ToString("F6");
            }

        }

        private void UpdateUIAlt()
        {
            if (seriesB.Points.Count > maxpointsAlt)
            {
                seriesB.Points.RemoveAt(0);
            }

            if (seriesB2.Points.Count > maxpointsAlt)
            {
                seriesB2.Points.RemoveAt(0);
            }


            //history Alt
            h_ActualPositionAlt.Add(new DataPoint(alt.CurrentTime, alt.filterValue));
            h_ActualVelocityAlt.Add(new DataPoint(alt.CurrentTime, alt.ActualVelocity));
            h_SetpointAlt.Add(new DataPoint(alt.CurrentTime, alt.SetpointPosition));
            h_SetpointVelocityAlt.Add(new DataPoint(alt.CurrentTime, alt.SetpointVelocity));

            if (h_ActualPositionAlt.Count > maxpointsAz) h_ActualPositionAlt.RemoveAt(0);
            if (h_ActualVelocityAlt.Count > maxpointsAz) h_ActualVelocityAlt.RemoveAt(0);
            if (h_FilterPositionAlt.Count > maxpointsAz) h_FilterPositionAlt.RemoveAt(0);
            if (h_FilterVelocityAlt.Count > maxpointsAz) h_FilterVelocityAlt.RemoveAt(0);
            if (h_SetpointAlt.Count > maxpointsAz) h_SetpointAlt.RemoveAt(0);
            if (h_SetpointVelocityAlt.Count > maxpointsAz) h_SetpointVelocityAlt.RemoveAt(0);

            // Line 1 (seriesB)
            double Val1Alt = GetValueBySelectionAlt(activeSelection1Alt);
            seriesB.Points.Add(new DataPoint(alt.CurrentTime, Val1Alt));
            seriesB.Title = GetTitleBySelection(activeSelection1Alt);
            if (seriesB.Points.Count > maxpointsAlt) seriesB.Points.RemoveAt(0);

            // Line 2 (seriesB2)
            if (activeSelection2Alt == 4) //None
            {
                seriesB2.IsVisible = false;
            }
            else
            {
                if (activeSelection2Alt == 2 || activeSelection2Alt == 3) //Setpoint
                {
                    seriesB2.IsVisible = alt.isGoto;
                }
                else
                {
                    seriesB2.IsVisible = true;
                }
            }

            double Value2Alt = GetValueBySelectionAlt(activeSelection2Alt);
            seriesB2.Points.Add(new DataPoint(alt.CurrentTime, Value2Alt));
            seriesB2.Title = GetTitleBySelection(activeSelection2Alt);
            if (seriesB2.Points.Count > maxpointsAlt) seriesB2.Points.RemoveAt(0);
            plotModelB.InvalidatePlot(true);


            txtActualPositionAlt.Text = alt.filterValue.ToString("F6");             //Position
            txtActualVelocityAlt.Text = alt.ActualVelocity.ToString("F6");              //Velocity
            txtActualNoiseAlt.Text = myNoiseAlt.ActualNoise.ToString("F6");             //Noise
            txtActualAccelerationAlt.Text = alt.ActualAcceleration.ToString("F6");      //Acceleration
            txtFilteredPositionAlt.Text = alt.filterValue.ToString("F6");               //Filter Pos
            txtFilteredVelocityAlt.Text = alt.ActualVelocityFilter.ToString("F6");      //FilterVel
            txtOutputPIDAlt.Text = alt.OutputPID.ToString("F6");
            txttunningOutputPIDAlt.Text = alt.OutputPID.ToString("F6");
            Inertia.Text = alt.currentInertia.ToString("F6");
        }

        // =========================================================
        // UpdateParameter
        // Azimuth
        // =========================================================

        private void OnNumericInput_Enter(object sender, EventArgs e)
        {
            if (sender is Guna.UI2.WinForms.Guna2TextBox txt)
            {
                _tempValueBeforeEdit = txt.Text;
            }
        }

        private void OnNumericInput_Leave(object sender, EventArgs e)
        {
            if (sender is Guna.UI2.WinForms.Guna2TextBox txt)
            {
                if (!double.TryParse(txt.Text, out double result))
                {
                    myMsgBox.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
                    myMsgBox.Show("Please enter a valid numeric value.", "Invalid Format");
                    txt.Text = _tempValueBeforeEdit;
                    return;
                }

                bool isRangeLimited = (txt == txtAlpha) || (txt == txtAlphaAlt) ||
                                      (txt == txtDamping) || (txt == txtDampingAlt);

                if (isRangeLimited)
                {
                    if (result < 0.0 || result > 1.0)
                    {
                        myMsgBox.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
                        myMsgBox.Show("Value must be between 0.0 and 1.0", "Range Error");

                        txt.Text = _tempValueBeforeEdit;
                        return;
                    }
                }

                bool isTimeLoopLimit = (txt == txtTimeloop) || (txt == txtMaxLoopAlt);

                if (isTimeLoopLimit)
                {
                    if (result < 10.0)
                    {
                        myMsgBox.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
                        myMsgBox.Show("Control Loop Interval must be greater than or equal to 10.", "Range Error");
                        txt.Text = _tempValueBeforeEdit;
                        return;
                    }
                }

                txt.Text = result.ToString("F6");
            }
        }

        private void AttachValidationEvents()
        {
            var numericTextBoxes = new Guna.UI2.WinForms.Guna2TextBox[]
            {
        // --- Azimuth Inputs ---
        txtSetpointPosition, txtSetpointVelocity,
        txtPositionKp, txtPositionKi, txtPositionKd,
        txtVelocityKp, txtVelocityKi, txtVelocityKd,
        txtMinStdDev, txtmaxStdDev,
        txtMaxVelocity, txtMaxTorque, txtDamping,txtMinMovingVelocity,
        txtMaxPositionLimit, txtMinPositionLimit,
        txtMaxAcceleration, txtPositionLimitMargin,
        txtStaticF, txtKineticF, txtCutoffspeed,
        txtMassAz, txtlAz,
        txtWindowSize, txtAlpha, txtQ, txtR, txtMaxPoints, txtTimeloop,

        // --- Altitude Inputs ---
        txtSetpointPositionAlt, txtSetpointVelocityAlt,
        txtKpPosAlt, txtKiPosAlt, txtKdPosAlt,
        txtKpVelAlt, txtKiVelAlt, txtKdVelAlt,
        txtMinStdDevAlt, txtMaxStdDevAlt,
        txtMaxVelAlt, txtMaxTorqueAlt, txtDampingAlt,txtMinMovingVelocityAlt,
        txtMaxPosAlt, txtMinPosAlt,
        txtMaxAccAlt, txtPosLimitAlt,
        txtStaticFAlt, txtKineticFAlt, txtCutoffspeedAlt,
        txtMassAlt, txtlAlt,
        txtWindowSizeAlt, txtAlphaAlt, txtQAlt, txtRAlt, txtMaxPointAlt, txtMaxLoopAlt
            };

            foreach (var txt in numericTextBoxes)
            {
                txt.Enter += OnNumericInput_Enter;
                txt.Leave += OnNumericInput_Leave;
            }
        }

        private void UpdateParametersAz()
        {

            //Setpoint Position
            if (double.TryParse(txtSetpointPosition.Text, out double newSetpoint))
            {
                az.SetpointPosition = newSetpoint;
            }

            //Setpoint Veloxity
            if (double.TryParse(txtSetpointVelocity.Text, out double newSetpointVelocity))
            {
                az.SetpointVelocity = newSetpointVelocity;
            }

            //PID pos
            if (double.TryParse(txtPositionKp.Text, out double newPosKp))
            {
                az.PIDpos.Kp = newPosKp;
            }
            if (double.TryParse(txtPositionKi.Text, out double newPosKi))
            {
                az.PIDpos.Ki = newPosKi;
            }
            if (double.TryParse(txtPositionKd.Text, out double newPOsKd))
            {
                az.PIDpos.Kd = newPOsKd;
            }

            //PID vel
            if (double.TryParse(txtVelocityKp.Text, out double newVelKp))
            {
                az.PIDVel.Kp = newVelKp;
            }
            if (double.TryParse(txtVelocityKi.Text, out double newVelKi))
            {
                az.PIDVel.Ki = newVelKi;
            }
            if (double.TryParse(txtVelocityKd.Text, out double newVelKd))
            {
                az.PIDVel.Kd = newVelKd;
            }

            //Noise
            if (double.TryParse(txtMinStdDev.Text, out double newminStdDev))
            {
                myNoiseAz.minstdDev = newminStdDev;
            }

            if (double.TryParse(txtmaxStdDev.Text, out double newmaxStdDev))
            {
                myNoiseAz.maxstdDev = newmaxStdDev;
            }

            //Timelooop 
            if (double.TryParse(txtTimeloop.Text, out double tempLoop))
            {
                int newtimeloop = (int)tempLoop; //  double -> int

                if (newtimeloop >= 10)
                {
                    az.SetTimerInterval(newtimeloop);
                }
            }

            //Moving Average Filter
            if (double.TryParse(txtWindowSize.Text, out double newWindowsize))
            {
                if (myFilterAz is Filter.MovingAverageFilter mvFilter)
                {
                    mvFilter.WindowSize = (int)newWindowsize;
                    myFilterAz.Reset();
                }
            }

            //Low Pass Filter
            if (double.TryParse(txtAlpha.Text, out double newAlpha))
            {
                if (myFilterAz is Filter.LowPassFilter lpFilter)
                {
                    lpFilter.Alpha = newAlpha;
                    myFilterAz.Reset();
                }
            }

            //Kalman Filter
            if (double.TryParse(txtQ.Text, out double newQ))
            {
                if (newQ < 0.0) newQ = 0.0;

                txtQ.Text = newQ.ToString("F6");

                if (myFilterAz is Filter.KalmanFilter kmFilter)
                {
                    kmFilter.Q = newQ;
                    myFilterAz.Reset();
                }
            }

            if (double.TryParse(txtR.Text, out double newR))
            {
                if (newR < 0.0) newR = 0.0;
                txtR.Text = newR.ToString("F6");

                if (myFilterAz is Filter.KalmanFilter kmFilter)
                {
                    kmFilter.R = newR;
                    myFilterAz.Reset();
                }
            }

            //Max Points in Polt
            if (double.TryParse(txtMaxPoints.Text, out double newMaxPoint))
            {
                maxpointsAz = (int)newMaxPoint;
            }

            //Max Velocity
            if (double.TryParse(txtMaxVelocity.Text, out double newMaxVelocity))
            {
                az.MaxVelocity = newMaxVelocity;
            }

            //Min Velocity
            if (double.TryParse(txtMinMovingVelocity.Text, out double newminVelAz))
            {
                az.MinMovingVelocity = newminVelAz;
            }

            //Max Torque
            if (double.TryParse(txtMaxTorque.Text, out double newMaxTorque))
            {
                az.MaxTorque = newMaxTorque;
            }


            //DampingFactor
            if (double.TryParse(txtDamping.Text, out double newDamping))
            {
                az.DampingFactor = newDamping;
            }

            //Max Position Limit
            if (double.TryParse(txtMaxPositionLimit.Text, out double newMaxPositionLimit))
            {
                az.MaxPositionLimit = newMaxPositionLimit;
            }

            //Min Position Limit
            if (double.TryParse(txtMinPositionLimit.Text, out double newMinPositionLimit))
            {
                az.MinPositionLimit = newMinPositionLimit;
            }

            //Max Acceleration
            if (double.TryParse(txtMaxAcceleration.Text, out double newMaxAcceleration))
            {
                az.MaxAcceleration = newMaxAcceleration;
            }

            switch (az.currentMode)
            {
                case AxisSystem.ControlMode.Position:
                    if (double.TryParse(txtSetpointPosition.Text, out double newPos))
                        az.SetpointPosition = newPos;
                    break;

                case AxisSystem.ControlMode.Velocity:
                    if (double.TryParse(txtSetpointVelocity.Text, out double newVel))
                        az.SetpointVelocity = newVel;
                    break;
            }

            //Position Limit Margin
            if (double.TryParse(txtPositionLimitMargin.Text, out double newPositionLimitMargin))
            {
                az.PositionLimitMargin = newPositionLimitMargin;
            }

            //Static Friction
            if (double.TryParse(txtStaticF.Text, out double newStaticFAz))
            {
                az.MyFriction.StaticFriction = newStaticFAz;
            }
            if (double.TryParse(txtKineticF.Text, out double newKineticFAz))
            {
                az.MyFriction.KineticFriction = newKineticFAz;
            }
            if (double.TryParse(txtCutoffspeed.Text, out double newCutoffSpeedAz))
            {
                az.MyFriction.CutOffSpeed = newCutoffSpeedAz;
            }

            //Inertia
            if (double.TryParse(txtMassAz.Text, out double newWeightAz))
            {
                az.MyInertia.Weight = newWeightAz;
                az.MyInertia.Weight = newWeightAz;
            }
            if (double.TryParse(txtlAz.Text, out double newlaz))
            {
                az.MyInertia.L = newlaz;
                az.MyInertia.L = newlaz;
            }
            az.MyInertia.Calculate(alt.filterValue);
            txtInertia.Text = az.MyInertia.I.ToString("F6");
        }

        // =========================================================
        // UpdateParameter
        // Altitude
        // =========================================================
        private void UpdateParametersAlt()
        {

            //Setpoint
            if (double.TryParse(txtSetpointPositionAlt.Text, out double newSetpointPosAlt))
            {
                alt.SetpointPosition = newSetpointPosAlt;
            }
            if (double.TryParse(txtSetpointVelocityAlt.Text, out double newSetpointVelAlt))
            {
                alt.SetpointVelocity = newSetpointVelAlt;
            }

            //PID Pos
            if (double.TryParse(txtKpPosAlt.Text, out double newposKp))
            {
                alt.PIDpos.Kp = newposKp;
            }
            if (double.TryParse(txtKiPosAlt.Text, out double newposKi))
            {
                alt.PIDpos.Ki = newposKi;
            }
            if (double.TryParse(txtKdPosAlt.Text, out double newposKd))
            {
                alt.PIDpos.Kd = newposKd;
            }

            //PID vel
            if (double.TryParse(txtKpVelAlt.Text, out double newVelKp))
            {
                alt.PIDVel.Kp = newVelKp;
            }
            if (double.TryParse(txtKiVelAlt.Text, out double newVelKi))
            {
                alt.PIDVel.Ki = newVelKi;
            }
            if (double.TryParse(txtKdVelAlt.Text, out double newVelKd))
            {
                alt.PIDVel.Kd = newVelKd;
            }


            //Timelooop 
            if (double.TryParse(txtMaxLoopAlt.Text, out double newMaxloop))
            {
                int newtimeloop = (int)newMaxloop; //  double -> int

                if (newtimeloop >= 10)
                {
                    alt.SetTimerInterval(newtimeloop);
                }
            }

            //Position Limit Margin
            if (double.TryParse(txtPosLimitAlt.Text, out double newPosLimitAlt))
            {
                alt.PositionLimitMargin = newPosLimitAlt;
            }

            //Max Position Limit
            if (double.TryParse(txtMaxPosAlt.Text, out double newMaxPosAlt))
            {
                alt.MaxPositionLimit = newMaxPosAlt;
            }

            //Min Position Limit
            if (double.TryParse(txtMinPosAlt.Text, out double newMinPosAlt))
            {
                alt.MinPositionLimit = newMinPosAlt;
            }

            //Max Velocity
            if (double.TryParse(txtMaxVelAlt.Text, out double newMaxVelAlt))
            {
                alt.MaxVelocity = newMaxVelAlt;
            }

            //Min Velocity
            if (double.TryParse(txtMinMovingVelocityAlt.Text, out double newMinVelAlt))
            {
                alt.MinMovingVelocity = newMinVelAlt;
            }

            //Damping
            if (double.TryParse(txtDampingAlt.Text, out double newDampingAlt))
            {
                alt.DampingFactor = newDampingAlt;
            }

            //MaxTorque
            if (double.TryParse(txtMaxTorqueAlt.Text, out double newMaxTorqueAlt))
            {
                alt.MaxTorque = newMaxTorqueAlt;
            }

            //Noise
            if (double.TryParse(txtMinStdDevAlt.Text, out double newminStdDevAlt))
            {
                myNoiseAlt.minstdDev = newminStdDevAlt;
            }

            if (double.TryParse(txtMaxStdDevAlt.Text, out double newmaxStdDevAlt))
            {
                myNoiseAlt.maxstdDev = newmaxStdDevAlt;
            }

            //Max Points in Polt
            if (double.TryParse(txtMaxPointAlt.Text, out double newMaxPointAlt))
            {
                maxpointsAlt = (int)newMaxPointAlt;
            }

            //Moving Average Filter
            if (double.TryParse(txtWindowSizeAlt.Text, out double newWindowsizeAlt))
            {
                if (myFilterAlt is Filter.MovingAverageFilter mvFilter)
                {
                    mvFilter.WindowSize = (int)newWindowsizeAlt;
                    alt.MyFilter = myFilterAlt;
                    myFilterAlt.Reset();
                }
            }

            //Low Pass Filter
            if (double.TryParse(txtAlphaAlt.Text, out double newAlphaAlt))
            {
                if (myFilterAlt is Filter.LowPassFilter lpFilter)
                {
                    lpFilter.Alpha = newAlphaAlt;
                    myFilterAlt.Reset();
                }
            }

            //Kalman Filter
            if (double.TryParse(txtQAlt.Text, out double newQAlt))
            {
                if (newQAlt < 0.0) newQAlt = 0.0;

                txtQAlt.Text = newQAlt.ToString("F6");

                if (myFilterAlt is Filter.KalmanFilter kmFilter)
                {
                    kmFilter.Q = newQAlt;
                    myFilterAlt.Reset();
                }
            }

            if (double.TryParse(txtRAlt.Text, out double newRAlt))
            {
                if (newRAlt < 0.0) newRAlt = 0.0;
                txtRAlt.Text = newRAlt.ToString("F6");

                if (myFilterAlt is Filter.KalmanFilter kmFilter)
                {
                    kmFilter.R = newRAlt;
                    myFilterAlt.Reset();
                }
            }

            //Max Acceleration
            if (double.TryParse(txtMaxAccAlt.Text, out double newMaxAccAlt))
            {
                alt.MaxAcceleration = newMaxAccAlt;
            }

            //Static Friction
            if (double.TryParse(txtStaticFAlt.Text, out double newStaticFAlt))
            {
                alt.MyFriction.StaticFriction = newStaticFAlt;
            }
            if (double.TryParse(txtKineticFAlt.Text, out double newKineticFAlt))
            {
                alt.MyFriction.KineticFriction = newKineticFAlt;
            }
            if (double.TryParse(txtCutoffspeedAlt.Text, out double newCutoffSpeedAlt))
            {
                alt.MyFriction.CutOffSpeed = newCutoffSpeedAlt;
            }

            //Inertia
            if (double.TryParse(txtMassAlt.Text, out double newWeight))
            {
                alt.MyInertia.Weight = newWeight;
                alt.MyInertia.Weight = newWeight;
            }
            if (double.TryParse(txtlAlt.Text, out double newl))
            {
                alt.MyInertia.L = newl;
                alt.MyInertia.L = newl;
            }
            alt.MyInertia.Calculate(0);
            Inertia.Text = alt.MyInertia.I.ToString("F6");
        }

        // =========================================================
        //Combobox of Filter
        //Azimuth
        // =========================================================

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            switch (guna2ComboBox1.SelectedIndex)
            {
                case 0:
                    myFilterAz = null;
                    az.MyFilter = null;
                    txtWindowSize.Enabled = false;
                    txtAlpha.Enabled = false;
                    txtQ.Enabled = false;
                    txtR.Enabled = false;
                    seriesA2.Title = "Filter Off";
                    break;

                case 1:
                    int winSize = 5;
                    if (int.TryParse(txtWindowSize.Text, out int w) && w > 0) winSize = w;

                    var mvFilter = new Filter.MovingAverageFilter(winSize);
                    myFilterAz = mvFilter;
                    az.MyFilter = myFilterAz;
                    txtWindowSize.Enabled = true;
                    txtAlpha.Enabled = false;
                    txtQ.Enabled = false;
                    txtR.Enabled = false;
                    txtWindowSize.Text = mvFilter.WindowSize.ToString();
                    seriesA2.Title = "Moving Average Data";
                    break;

                case 2:
                    double alpha = 0.1;
                    if (double.TryParse(txtAlpha.Text, out double a)) alpha = a;
                    var lpFilter = new Filter.LowPassFilter(alpha);
                    myFilterAz = lpFilter;
                    az.MyFilter = myFilterAz;
                    txtAlpha.Enabled = true;
                    txtWindowSize.Enabled = false;
                    txtQ.Enabled = false;
                    txtR.Enabled = false;
                    txtAlpha.Text = lpFilter.Alpha.ToString("F6");
                    seriesA2.Title = "Low Pass Data";
                    break;

                case 3:
                    double qVal = 0.0001;
                    double rVal = 0.01;
                    if (double.TryParse(txtQ.Text, out double q)) qVal = q;
                    if (double.TryParse(txtR.Text, out double r)) rVal = r;

                    var kmFilter = new Filter.KalmanFilter(qVal, rVal);
                    myFilterAz = kmFilter;
                    az.MyFilter = myFilterAz;
                    txtQ.Enabled = true;
                    txtR.Enabled = true;
                    txtWindowSize.Enabled = false;
                    txtAlpha.Enabled = false;
                    txtQ.Text = kmFilter.Q.ToString("F6");
                    txtR.Text = kmFilter.R.ToString("F6");
                    seriesA2.Title = "Kalman Filter Data";
                    break;

                default:
                    myFilterAz = null;
                    az.MyFilter = null;
                    txtWindowSize.Enabled = false;
                    txtAlpha.Enabled = false;
                    txtQ.Enabled = false;
                    txtR.Enabled = false;
                    seriesA2.Title = "Filter Off";
                    break;
            }

            az.isFirstFilterLoop = true;
            seriesA2.Points.Clear();

            //seriesPositionFilter
            if (seriesA.Points.Count > 0)
            {
                if (myFilterAz != null)
                {
                    myFilterAz.Reset();
                    foreach (var point in seriesA.Points)
                    {
                        double reCalculatedValue = myFilterAz.Process(point.Y);
                        seriesA2.Points.Add(new DataPoint(point.X, reCalculatedValue));

                        //seriesVelocityFilter
                        double calculatedVelocity = 0;
                        int count = seriesA2.Points.Count;
                        if (count >= 2)
                        {
                            DataPoint pCurrent = seriesA2.Points[count - 1];
                            DataPoint pPrev = seriesA2.Points[count - 2];

                            double dt = pCurrent.X - pPrev.X;
                            double dx = pCurrent.Y - pPrev.Y;

                            if (dt > 0)
                            {
                                calculatedVelocity = dx / dt;
                            }
                        }

                        if (activeSelection2 != 2 && activeSelection2 != 3)
                        {
                            ComboboxLine2_SelectedIndexChanged(sender, e);
                        }
                    }
                }
            }

            plotModelA.InvalidatePlot(true);
        }

        // =========================================================
        //Combobox of Filter
        //Altitude
        // =========================================================
        private void guna2ComboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (guna2ComboBox5.SelectedIndex)
            {
                case 0: // Filter Off
                    myFilterAlt = null;
                    alt.MyFilter = null;
                    txtWindowSizeAlt.Enabled = false;
                    txtAlphaAlt.Enabled = false;
                    txtQAlt.Enabled = false;
                    txtRAlt.Enabled = false;
                    seriesB2.Title = "Filter Off";
                    break;

                case 1: // Moving Average
                    int winSize = 20;
                    if (int.TryParse(txtWindowSizeAlt.Text, out int w) && w > 0) winSize = w;

                    var mvFilter = new Filter.MovingAverageFilter(winSize);
                    myFilterAlt = mvFilter;
                    alt.MyFilter = myFilterAlt;

                    txtWindowSizeAlt.Enabled = true;
                    txtAlphaAlt.Enabled = false;
                    txtQAlt.Enabled = false;
                    txtRAlt.Enabled = false;

                    txtWindowSizeAlt.Text = mvFilter.WindowSize.ToString();
                    seriesB2.Title = "Moving Average Data";
                    break;

                case 2: // Low Pass
                    double alpha = 0.1;
                    if (double.TryParse(txtAlphaAlt.Text, out double a)) alpha = a;
                    var lpFilter = new Filter.LowPassFilter(alpha);
                    myFilterAlt = lpFilter;
                    alt.MyFilter = myFilterAlt;

                    txtAlphaAlt.Enabled = true;
                    txtWindowSizeAlt.Enabled = false;
                    txtQAlt.Enabled = false;
                    txtRAlt.Enabled = false;

                    txtAlphaAlt.Text = lpFilter.Alpha.ToString("F6");
                    seriesB2.Title = "Low Pass Data";
                    break;

                case 3: //Kalman

                    double qVal = 0.0001;
                    double rVal = 0.01;
                    if (double.TryParse(txtQAlt.Text, out double q)) qVal = q;
                    if (double.TryParse(txtRAlt.Text, out double r)) rVal = r;
                    var kmFilter = new Filter.KalmanFilter(qVal, rVal);
                    myFilterAlt = kmFilter;
                    alt.MyFilter = myFilterAlt;

                    txtQAlt.Enabled = true;
                    txtRAlt.Enabled = true;
                    txtWindowSizeAlt.Enabled = false;
                    txtAlphaAlt.Enabled = false;

                    txtQAlt.Text = kmFilter.Q.ToString("F6");
                    txtRAlt.Text = kmFilter.R.ToString("F6");
                    seriesB2.Title = "Kalman Filter Data";
                    break;

                default:
                    myFilterAlt = null;
                    alt.MyFilter = null;
                    txtWindowSizeAlt.Enabled = false;
                    txtAlphaAlt.Enabled = false;
                    txtQAlt.Enabled = false;
                    txtRAlt.Enabled = false;
                    seriesB2.Title = "Filter Off";
                    break;
            }

            alt.isFirstFilterLoop = true;
            seriesB2.Points.Clear();

            if (seriesB.Points.Count > 0)
            {
                if (myFilterAlt != null)
                {
                    myFilterAlt.Reset();
                    foreach (var point in seriesB.Points)
                    {
                        double reCalculatedValue = myFilterAlt.Process(point.Y);
                        seriesB2.Points.Add(new DataPoint(point.X, reCalculatedValue));
                    }
                }
            }

            plotModelB.InvalidatePlot(true);

        }

        // =========================================================
        // btnGoto
        // Azimuth
        // =========================================================
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (az.isGoto == false)
            {
                if (double.TryParse(txtSetpointPosition.Text, out double pos))
                {
                    az.SetpointPosition = pos;
                }
                else
                {
                    if (double.TryParse(txtSetpointVelocity.Text, out double val))
                    {
                        az.SetpointVelocity = val;
                    }
                }
                UpdateParametersAz();

                az.PIDpos.Reset();
                az.PIDVel.Reset();
                az.OutputPID = 0;

                az.isGoto = true;
                btnStart.Text = "Stop";
                btnStart.FillColor = Color.FromArgb(59, 130, 246);
                btnStart.HoverState.FillColor = Color.FromArgb(37, 99, 235);
            }
            else
            {
                btnStart.Text = "Goto";
                az.isGoto = false;
                Az_OnAutoStop();
                az.OutputPID = 0;
                az.PIDpos.Reset();
                az.PIDVel.Reset();
                txtOutputPID.Text = "0.000000";
                txttunningOutputPID.Text = "0.000000";
                txtnetTorqueAz.Text = "0.000000";
                txtFrictionTorqueAz.Text = "0.000000";

                btnStart.FillColor = Color.Silver;
                btnStart.HoverState.FillColor = Color.DarkGray;
            }
            plotModelA.InvalidatePlot(true);
        }

        // =========================================================
        // btnGoto
        // Altitude
        // =========================================================
        private void btnStartAlt_Click(object sender, EventArgs e)
        {
            if (alt.isGoto == false)
            {
                if (double.TryParse(txtSetpointPositionAlt.Text, out double posAlt))
                {
                    alt.SetpointPosition = posAlt;
                }
                else
                {
                    if (double.TryParse(txtSetpointVelocityAlt.Text, out double velAlt))
                    {
                        alt.SetpointVelocity = velAlt;
                    }
                }
                UpdateParametersAlt();
                alt.PIDpos.Reset();
                alt.PIDVel.Reset();
                alt.OutputPID = 0;
                btnStartAlt.Text = "Stop";
                alt.isGoto = true;
                btnStartAlt.FillColor = Color.FromArgb(59, 130, 246);
                btnStartAlt.HoverState.FillColor = Color.FromArgb(37, 99, 235);
            }
            else
            {
                btnStartAlt.Text = "Goto";
                alt.isGoto = false;
                Az_OnAutoStop();
                alt.OutputPID = 0;
                alt.PIDpos.Reset();
                alt.PIDVel.Reset();
                txtOutputPIDAlt.Text = "0.000000";
                txttunningOutputPIDAlt.Text = "0.000000";
                txtNetTorqueAlt.Text = "0.000000";
                txtFrictionAlt.Text = "0.000000";

                btnStartAlt.FillColor = Color.Silver;
                btnStartAlt.HoverState.FillColor = Color.DarkGray;
            }
            plotModelB.InvalidatePlot(true);
        }

        // =========================================================
        //Combobox Az Line 1
        // =========================================================

        private void ComboboxLine1_SelectedIndexChanged(object sender, EventArgs e)
        {
            activeSelection1 = ComboboxLine1.SelectedIndex;
            seriesA.Points.Clear();

            switch (activeSelection1)
            {
                case 0: seriesA.Points.AddRange(h_ActualPosition); break;
                case 1: seriesA.Points.AddRange(h_ActualVelocity); break;
                case 2: seriesA.Points.AddRange(h_Setpoint); break;

                    seriesA.Title = GetTitleBySelection(activeSelection1);
                    plotModelA.InvalidatePlot(true);
            }
        }

        // สำหรับแกน Azimuth
        private void Az_OnAutoStop()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(Az_OnAutoStop));
                return;
            }

            btnStart.Text = "Goto";
            btnStart.FillColor = Color.Silver;
            btnStart.HoverState.FillColor = Color.DarkGray;
        }

        // สำหรับแกน Altitude
        private void Alt_OnAutoStop()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(Alt_OnAutoStop));
                return;
            }

            btnStartAlt.Text = "Goto";
            btnStartAlt.FillColor = Color.Silver;
            btnStartAlt.HoverState.FillColor = Color.DarkGray;
        }

        // =========================================================
        //Combobox Az Line 2
        // =========================================================
        private void ComboboxLine2_SelectedIndexChanged(object sender, EventArgs e)
        {
            activeSelection2 = ComboboxLine2.SelectedIndex;
            seriesA2.Points.Clear();

            if (activeSelection2 == 4) // None
            {
                seriesA2.IsVisible = false;
            }
            else
            {
                if (activeSelection2 == 2 || activeSelection2 == 3)
                {
                    seriesA2.IsVisible = az.isGoto;
                }
                else
                {
                    seriesA2.IsVisible = true;
                }

                switch (activeSelection2)
                {
                    case 0: seriesA2.Points.AddRange(h_ActualPosition); break;
                    case 1: seriesA2.Points.AddRange(h_ActualVelocity); break;
                    case 2: seriesA2.Points.AddRange(h_Setpoint); break;
                    case 3: seriesA2.Points.AddRange(h_SetpointVelocity); break;
                }
                seriesA2.Title = GetTitleBySelection(activeSelection2);
            }

            plotModelA.InvalidatePlot(true);
        }

        // =========================================================
        //Combobox Alt Line 1
        // =========================================================
        private void ComboboxLine1Alt_SelectedIndexChanged(object sender, EventArgs e)
        {
            activeSelection1Alt = ComboboxLine1Alt.SelectedIndex;
            seriesB.Points.Clear();

            switch (activeSelection1Alt)
            {
                case 0: seriesB.Points.AddRange(h_ActualPositionAlt); break;
                case 1: seriesB.Points.AddRange(h_ActualVelocityAlt); break;
                case 2: seriesB.Points.AddRange(h_SetpointAlt); break;

                    seriesB.Title = GetTitleBySelection(activeSelection1Alt);
                    plotModelB.InvalidatePlot(true);
            }
        }

        // =========================================================
        //Combobox Alt Line 2
        // =========================================================
        private void ComboboxLine2Alt_SelectedIndexChanged(object sender, EventArgs e)
        {
            activeSelection2Alt = ComboboxLine2Alt.SelectedIndex;
            seriesB2.Points.Clear();

            if (activeSelection2Alt == 4) //None
            {
                seriesB2.IsVisible = false;
            }
            else
            {
                if (activeSelection2Alt == 2 || activeSelection2Alt == 3)
                {
                    seriesB2.IsVisible = alt.isGoto;
                }
                else
                {
                    seriesB2.IsVisible = true;
                }

                switch (activeSelection2Alt)
                {
                    case 0: seriesB2.Points.AddRange(h_ActualPositionAlt); break;
                    case 1: seriesB2.Points.AddRange(h_ActualVelocityAlt); break;
                    case 2: seriesB2.Points.AddRange(h_SetpointAlt); break;
                    case 3: seriesB2.Points.AddRange(h_SetpointVelocityAlt); break;
                }
                seriesB2.Title = GetTitleBySelection(activeSelection2Alt);
            }
            plotModelB.InvalidatePlot(true);
        }

        // =========================================================
        //Combobox of PIDMode
        //Azimuth
        // =========================================================
        private void ComboboxPIDMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (ComboboxPIDMode.SelectedIndex)
            {
                case 0:
                    az.currentMode = AxisSystem.ControlMode.Position;
                    ComboboxLine1.SelectedIndex = 0;
                    ComboboxLine2.SelectedIndex = 2;
                    break;
                case 1:
                    az.currentMode = AxisSystem.ControlMode.Velocity;
                    ComboboxLine1.SelectedIndex = 1;
                    ComboboxLine2.SelectedIndex = 3;
                    break;
            }

            if (az.currentMode == AxisSystem.ControlMode.Position)
            {
                txtSetpointPosition.Enabled = true;
                txtPositionKp.Enabled = true;
                txtPositionKi.Enabled = true;
                txtPositionKd.Enabled = true;
                txtSetpointVelocity.Enabled = false;
                txtVelocityKp.Enabled = false;
                txtVelocityKi.Enabled = false;
                txtVelocityKd.Enabled = false;
            }
            else
            {
                txtSetpointPosition.Enabled = false;
                txtPositionKp.Enabled = false;
                txtPositionKi.Enabled = false;
                txtPositionKd.Enabled = false;
                txtSetpointVelocity.Enabled = true;
                txtVelocityKp.Enabled = true;
                txtVelocityKi.Enabled = true;
                txtVelocityKd.Enabled = true;
            }

            if (az.PIDpos != null) az.PIDpos.Reset();

        }

        // =========================================================
        //Combobox of PIDMode
        //Altitude
        // =========================================================
        private void ComboboxPIDModeAlt_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (ComboboxPIDModeAlt.SelectedIndex)
            {
                case 0:
                    alt.currentMode = AxisSystem.ControlMode.Position;
                    ComboboxLine1Alt.SelectedIndex = 0;
                    ComboboxLine2Alt.SelectedIndex = 2;
                    break;

                case 1:
                    alt.currentMode = AxisSystem.ControlMode.Velocity;
                    ComboboxLine1Alt.SelectedIndex = 1;
                    ComboboxLine2Alt.SelectedIndex = 3;
                    break;
            }

            if (alt.currentMode == AxisSystem.ControlMode.Position)
            {
                //Pos
                txtSetpointPositionAlt.Enabled = true;
                txtKpPosAlt.Enabled = true;
                txtKiPosAlt.Enabled = true;
                txtKdPosAlt.Enabled = true;
                //Vel
                txtSetpointVelocityAlt.Enabled = false;
                txtKpVelAlt.Enabled = false;
                txtKiVelAlt.Enabled = false;
                txtKdVelAlt.Enabled = false;
            }
            else
            {
                //Pos
                txtSetpointPositionAlt.Enabled = false;
                txtKpPosAlt.Enabled = false;
                txtKiPosAlt.Enabled = false;
                txtKdPosAlt.Enabled = false;
                //Vel
                txtSetpointVelocityAlt.Enabled = true;
                txtKpVelAlt.Enabled = true;
                txtKiVelAlt.Enabled = true;
                txtKdVelAlt.Enabled = true;
            }
            if (alt.PIDpos != null)
            {
                alt.PIDpos.Reset();
            }
            else if (alt.PIDVel != null)
            {
                alt.PIDVel.Reset();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //TabControl
            myTabElipse = new Guna.UI2.WinForms.Guna2Elipse();
            myTabElipse.BorderRadius = 20;
            myTabElipse.TargetControl = guna2TabControl2;

            myTabElipse2 = new Guna.UI2.WinForms.Guna2Elipse();
            myTabElipse2.BorderRadius = 20;
            myTabElipse2.TargetControl = btnSaveAlt3;

            AttachValidationEvents();
            btnAxisStatus.Checked = true;
            btnAxisStatus2.Checked = true;

            guna2TabControl2.SelectedIndex = 0;
            btnSaveAlt3.SelectedIndex = 0;
            guna2ComboBox1.SelectedIndex = 0;
        }
        // =========================================================
        //btn Save
        // =========================================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveConfigurationToFile();
            this.ActiveControl = null;
        }
        private void btnSave2_Click(object sender, EventArgs e)
        {
            SaveConfigurationToFile();
            this.ActiveControl = null;
        }
        private void btnSave3_Click(object sender, EventArgs e)
        {
            SaveConfigurationToFile();
            this.ActiveControl = null;
        }
        private void btnSave4_Click(object sender, EventArgs e)
        {
            SaveConfigurationToFile();
            this.ActiveControl = null;
        }

        private void btnSaveAlt_Click(object sender, EventArgs e)
        {
            SaveConfigurationToFile();
        }

        private void btnSaveAlt1_Click(object sender, EventArgs e)
        {
            SaveConfigurationToFile();
        }

        private void btnSaveAlt2_Click(object sender, EventArgs e)
        {
            SaveConfigurationToFile();
        }

        private void guna2Button8_Click(object sender, EventArgs e)
        {
            SaveConfigurationToFile();
        }
        // =========================================================

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
            }
        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnAxisStatus_Click(object sender, EventArgs e)
        {
            guna2TabControl2.SelectedIndex = 0;
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            guna2TabControl2.SelectedIndex = 1;
        }

        private void btnTuning_Click(object sender, EventArgs e)
        {
            guna2TabControl2.SelectedIndex = 2;
        }

        private void btnFilter4_Click(object sender, EventArgs e)
        {
            guna2TabControl2.SelectedIndex = 3;
        }
        private void tab3_Click(object sender, EventArgs e)
        {

        }
        private void btnAxisStatus2_Click(object sender, EventArgs e)
        {
            btnSaveAlt3.SelectedIndex = 0;
        }

        private void btnSetting2_Click(object sender, EventArgs e)
        {
            btnSaveAlt3.SelectedIndex = 1;
        }

        private void btnTuning2_Click(object sender, EventArgs e)
        {
            btnSaveAlt3.SelectedIndex = 2;
        }

        private void btnFilter2_Click(object sender, EventArgs e)
        {
            btnSaveAlt3.SelectedIndex = 3;
        }

        private void Header_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtAlpha_Leave(object sender, EventArgs e)
        {

        }

        private void plotView2_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
        private void tab2_Click(object sender, EventArgs e)
        {

        }

        private void guna2GroupBox5_Click(object sender, EventArgs e)
        {

        }

        private void txtAlphaAlt_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2CustomGradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtMinMovingVelocityAlt_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2GroupBox3_Click(object sender, EventArgs e)
        {

        }
    }
}
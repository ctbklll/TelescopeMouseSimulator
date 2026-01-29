using System.IO;
using System.Text.Json; 

namespace Simulator
{
    public class AxisConfig
    {
        // --- PID Parameters ---
        public double KpPos { get; set; }
        public double KiPos { get; set; }
        public double KdPos { get; set; }
        public double KpVel { get; set; }
        public double KiVel { get; set; }
        public double KdVel { get; set; }

        // --- Setpoint ---
        public double SetpointPos { get; set; }
        public double SetpointVel { get; set; }

        // --- MinMax ---
        public double MaxTorque { get; set; }
        public double MaxVel { get; set; }
        public double MinVel { get; set; }
        public double MaxPos { get; set; }
        public double MinPos { get; set; }
        public double MaxAcc { get; set; }
        public double LimitMargin { get; set; }
        public int MaxPoints { get; set; }

        // --- Factor ---
        public double Damping { get; set; }
        public double staticF { get; set; }
        public double kineticF { get; set; } 
        public double velThreshold { get; set; } 

        // --- Noise ---
        public double minStdDev { get; set; }
        public double maxStdDev { get; set; }

        // --- Filter ---
        public int Windowsize{ get; set; }
        public double Alpha { get; set; }
        public double Q { get; set; }
        public double R { get; set; }

        //Inertia
        public double weight { get; set; }
        public double l { get; set; }
    }

    // Class หลักสำหรับเก็บ Config ทั้งหมด (Azimuth + Altitude)
    public class AppSettings
    {
        public AxisConfig Azimuth { get; set; }
        public AxisConfig Altitude { get; set; }
    }

    // Helper Class สำหรับ Load/Save
    public static class ConfigManager
    {
        private static string fileName = "simulator_config.json";
        private static string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);

        public static void Save(AppSettings settings)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(settings, options);
            File.WriteAllText(filePath, jsonString);
        }

        public static AppSettings Load()
        {
            if (File.Exists(filePath))
            {
                try
                {
                    string jsonString = File.ReadAllText(filePath);
                    return JsonSerializer.Deserialize<AppSettings>(jsonString);

                }
                catch
                {
                    return GetDefaultSettings();
                }
            }
            else
            {
                return GetDefaultSettings();
            }
        }

        public static AppSettings GetDefaultSettings()
        {
            return new AppSettings
            {
                Azimuth = new AxisConfig
                {
                    KpPos = 1.0,
                    KiPos = 0.0,
                    KdPos = 0.0,
                    KpVel = 2.0,
                    KiVel = 0.0,
                    KdVel = 0.0,
                    Damping = 0.99,
                    MaxTorque = 1000.0,
                    MaxVel = 10.0,
                    MinVel = -10.0,
                    MaxPos = 360.0,
                    MinPos = -10.0,
                    SetpointPos = 100.0,
                    SetpointVel = 10.0,
                    LimitMargin = 0.1,
                    MaxAcc = 1000.0,
                    minStdDev = 0.000001,
                    maxStdDev = 0.000008,
                    MaxPoints = 200,
                    Windowsize = 20,
                    Alpha = 0.1,
                    Q = 0.0001,
                    R = 0.01,
                    staticF = 10.0,
                    kineticF = 3.0,
                    velThreshold = 0.01,
                    weight = 100.0,
                    l = 0.4,


                },
                Altitude = new AxisConfig
                {
                    KpPos = 1.0,
                    KiPos = 0.0,
                    KdPos = 0.0,
                    KpVel = 2.0,
                    KiVel = 0.0,
                    KdVel = 0.0,
                    Damping = 0.98,
                    MaxTorque = 500.0,
                    MaxVel = 8.0,
                    MinVel = -8.0,
                    MaxPos = 90.0,
                    MinPos = -10.0,
                    SetpointPos = 60.0,
                    SetpointVel = 5.0,
                    LimitMargin = 0.5,
                    MaxAcc = 100.0,
                    minStdDev = 0.000002,
                    maxStdDev = 0.000009,
                    MaxPoints = 200,
                    Windowsize = 20,
                    Alpha = 0.1,
                    Q = 0.0001,
                    R = 0.01,
                    staticF = 5.0,
                    kineticF = 1.5,
                    velThreshold = 0.01,
                    weight = 50.0,
                    l = 0.05,
                }
            };
        }
    }
}

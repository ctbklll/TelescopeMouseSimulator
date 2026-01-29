using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq;

namespace Simulator
{
    public class Filter
    {
        public enum FilterType
        {
            None,
            MovingAverage,
            LowPass,
            Kalman
        }

        public interface IFilter
        {
            double Process(double measurement);
            void Reset();
        }

        // -------------------------------------------------------
        // Moving Average Filter
        public class MovingAverageFilter : IFilter
        {
            public int WindowSize { get; set; } = 10;
            private readonly Queue<double> _buffer = new Queue<double>();
            private double _sum = 0;

            public MovingAverageFilter(int windowSize)
            {
                WindowSize = windowSize;
            }

            public double Process(double measurement)
            {
                _buffer.Enqueue(measurement);
                _sum += measurement;
                if (_buffer.Count > WindowSize)
                {
                    _sum -= _buffer.Dequeue();
                }
                return _sum / _buffer.Count;
            }

            public void Reset()
            {
                _buffer.Clear();
                _sum = 0;
            }
        }

        // -------------------------------------------------------
        // Low Pass Filter

        public class LowPassFilter : IFilter
        {
            public double Alpha { get; set; } = 0.1;
            private double _lastEMA;
            private bool _isFirst = true;

            public LowPassFilter(double alpha)
            {
                Alpha = alpha;
            }

            public double Process(double measurement)
            {
                if (_isFirst)
                {
                    _lastEMA = measurement;
                    _isFirst = false;
                    return measurement;
                }

                _lastEMA = (Alpha * measurement) + (1 - Alpha) * _lastEMA;
                return _lastEMA;
            }
            public void Reset()
            {
                _isFirst = true;
                _lastEMA = 0;
            }
        }

        // -------------------------------------------------------
        // Kalman Filter
        public class KalmanFilter : IFilter
        {
            public double Q { get; set; } = 0.0001; // Process noise covariance (ความไม่เเน่นอนของระบบ)
            public double R { get; set; } = 0.01;   // Measurement noise covariance (ความไม่เเน่นอนของเซนเซอร์)
            private double A = 1.0;// State transition coefficient (ค่าสถานะก่อนหน้า)
            public double output { get; private set; } = 0.0;
            private double P = 1.0; // Estimation error covariance (ความไม่เเน่นอนของการประมาณค่า)
            private bool isInitialized = false;

            public KalmanFilter(double q, double r)
            {
                Q = q;
                R = r;
            }

            public double Process(double measurement)
            {
                if (!isInitialized)
                {
                    output = measurement;
                    isInitialized = true;

                    return output;
                }

                double PredictedEstimate = A * output;  
                double PredictedCovariance = (P * Math.Pow(A, 2)) + Q; 
                double KarmalGain = PredictedCovariance / (PredictedCovariance + R); 
                output = PredictedEstimate + KarmalGain * (measurement - PredictedEstimate);

                P = (1 - KarmalGain) * PredictedCovariance;

                return output;
            }
            public void Reset()
            {
                output = 0.0;
                P = 1.0;
                isInitialized = false;
            }

        }


    }
}





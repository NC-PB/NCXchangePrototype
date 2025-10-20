using ConverterPrototype.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace ConverterPrototype.Analytics
{
    internal class PointToPoint
    {
		private NcProgram _ncProgram;
		private List<NcPoint> _points;

        private List<Double> _result;


		public double[] CalcPointToPoint(NcProgram prog)
		{
			_ncProgram = prog;
            LoadPoints();
            CalculatePointToPointDistance();
            return _result.ToArray();
		}


        /// <summary>
        /// Extract all points from the NCProgram
        /// </summary>
		private void LoadPoints()
		{
            _points = new List<NcPoint>();

            NcPoint lastPoint = new NcPoint();
            NcPoint currentPoint = new NcPoint();

            foreach (NcLine line in _ncProgram.NcLine)
            {
                currentPoint = line.GetPoint();

                if (currentPoint.PointX == null) currentPoint.PointX = lastPoint.PointX;
                if (currentPoint.PointY == null) currentPoint.PointY = lastPoint.PointY;
                if (currentPoint.PointZ == null) currentPoint.PointZ = lastPoint.PointY;
                if (currentPoint.AngleA == null) currentPoint.AngleA = lastPoint.AngleA;
                if (currentPoint.AngleB == null) currentPoint.AngleB = lastPoint.AngleB;
                if (currentPoint.AngleC == null) currentPoint.AngleC = lastPoint.AngleC;

                _points.Add(currentPoint);

                lastPoint = currentPoint;
            }
        }

        private void CalculatePointToPointDistance()
        {
            _result = new List<double>();

            Point3D oldPoint = new Point3D(0, 0, 0);

            bool isFirstUsablePoint = true;

            foreach (NcPoint point in _points)
            {
                if (point.PointX == null || point.PointY == null || point.PointZ == null) continue;

                Point3D currentPoint = new Point3D((double)point.PointX, (double)point.PointY, (double)point.PointZ);

                if (isFirstUsablePoint)
                {
                    oldPoint = currentPoint;
                    isFirstUsablePoint = false;
                    continue;
                }

                double res = oldPoint.CalculateDistanceTo(currentPoint);

                _result.Add(res);

                oldPoint = currentPoint;
            }
        }
    }

    public class Point3D
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public Point3D(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public double CalculateDistanceTo(Point3D currPoint)
        {
            
            double deltaX = X - currPoint.X;
            double deltaY = Y - currPoint.Y;
            double deltaZ = Z - currPoint.Z;

            // Euclidian distance
            // https://en.wikipedia.org/wiki/Euclidean_distance
            //
            double distance = Math.Sqrt(deltaX * deltaX + deltaY * deltaY + deltaZ * deltaZ);

            return distance;
        }
    }
}

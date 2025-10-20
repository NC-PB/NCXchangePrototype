using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Numerics;
using ConverterPrototype.Model;

namespace ConverterPrototype.Analytics
{
    internal class AngularVariation
    {

        private NcProgram _ncProgram;
        private List<NcPoint> _points;

        private List<Double> _result;


        public double[] CalcAngularVariation(NcProgram prog)
        {
            _result = new List<Double>();
            _ncProgram = prog;
            LoadPoints();
            CalcAngularVariationResult();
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

                if (currentPoint.AngleA == null) currentPoint.AngleA = lastPoint.AngleA;
                if (currentPoint.AngleB == null) currentPoint.AngleB = lastPoint.AngleB;
                if (currentPoint.AngleC == null) currentPoint.AngleC = lastPoint.AngleC;

                _points.Add(currentPoint);

                lastPoint = currentPoint;
            }
        }

        private void CalcAngularVariationResult()
        {
            Vector3 oldVector = new Vector3(0,0,1);

            foreach(NcPoint point in _points)
            {
                //Convert degree to radians
                //
                float angleA = (float)((point.AngleA ?? 0) * Math.PI / 180.0);
                float angleB = (float)((point.AngleB ?? 0) * Math.PI / 180.0);
                float angleC = (float)((point.AngleC ?? 0) * Math.PI / 180.0);


                // Vector which will be rotated around the X, Y and Z axis (A,B,C)
                //
                Vector3 originalVector = new Vector3(0, 0, 1);


                // Rotate vector around A, B and C axis
                //
                Matrix4x4 rotationA = Matrix4x4.CreateRotationX(angleA);
                originalVector = Vector3.Transform(originalVector, rotationA);


                Matrix4x4 rotationB = Matrix4x4.CreateRotationY(angleB);
                originalVector = Vector3.Transform(originalVector, rotationB);


                Matrix4x4 rotationC = Matrix4x4.CreateRotationZ(angleC);
                originalVector = Vector3.Transform(originalVector, rotationC);




                #region Math
                //See https://www.wikihow.com/Find-the-Angle-Between-Two-Vectors for more information

                // Calculate the dot product of the two vectors
                //
                float dotProduct = Vector3.Dot(oldVector, originalVector);


                // Calculate the magnitudes (lengths) of the vectors
                //
                float magnitude1 = oldVector.Length();
                float magnitude2 = originalVector.Length();



                // Calculate the cosine of the angle between the vectors
                //
                float cosine = dotProduct / (magnitude1 * magnitude2);

                #endregion

                // Calculate angle (radians!)
                //
                float angleInRadians = (float)Math.Acos(cosine);

                // Convert the angle to degrees
                //
                float angleInDegrees = angleInRadians * (180.0f / (float)Math.PI);


                //Set the current vector as the old vector for the next iteration
                //
                oldVector = originalVector;

                _result.Add(angleInDegrees);
            }
        
        }
    }
}

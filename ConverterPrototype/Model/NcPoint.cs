namespace ConverterPrototype.Model
{
    public class NcPoint
    {
        //Point coordinates
        //
        private double? _pointX;
        private double? _pointY;
        private double? _pointZ;

        //Rotation axis angle
        //
        private double? _angleA;
        private double? _angleB;
        private double? _angleC;

        public NcPoint()
        {

        }

        public double? PointX
        {
            get { return _pointX; }
            set { _pointX = value; }
        }
        public double? PointY
        {
            get { return _pointY; }
            set { _pointY = value; }
        }
        public double? PointZ
        {
            get { return _pointZ; }
            set { _pointZ = value; }
        }



        public double? AngleA
        {
            get { return _angleA; }
            set { _angleA = value; }
        }
        public double? AngleB
        {
            get { return _angleB; }
            set { _angleB = value; }
        }
        public double? AngleC
        {
            get { return _angleC; }
            set { _angleC = value; }
        }


    }
}

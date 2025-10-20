namespace ConverterPrototype.Model
{
    internal class Matrix : NCData
    {
        private double _shiftX;
        private double _shiftY;
        private double _shiftZ;

        public double ShiftX
        {
            get { return _shiftX; }
            set { _shiftX = value; }
        }

        public double ShiftY
        {
            get { return _shiftY; }
            set { _shiftY = value; }
        }

        public double ShiftZ
        {
            get { return _shiftZ; }
            set { _shiftZ = value; }
        }

        public Matrix()
        {
            _shiftX = 0;
            _shiftY = 0;
            _shiftZ = 0;
        }




        public override string GetInterCode()
        {
            string result = $"[MATRIX] [SHIFT:X={_shiftX}] [SHIFT:Y={_shiftY}] [SHIFT:Z={_shiftZ}]";

            return result;
        }



    }
}

namespace ConverterPrototype.Model
{
    internal class Spindle : NCData
    {
        private string _direction;

        public string direction
        {
            get { return _direction; }
            set { _direction = value; }
        }


        public Spindle()
        {
            base.SetFunction("SPINDLE");
        }

        public override string GetInterCode()
        {
            string result = base.prefix + base.GetFunction() + (base.GetAddress() == null ? "" : ":" + base.GetAddress()) + "=" + _direction + base.suffix;
            return result.Trim();
        }

    }

    public static class SpindleRotation
    {
        public static readonly string CW = "CW";
        public static readonly string CCW = "CCW";
        public static readonly string Stop = "STOP";

    }
}

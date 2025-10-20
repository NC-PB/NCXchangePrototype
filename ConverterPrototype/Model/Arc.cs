using System.Text;

namespace ConverterPrototype.Model
{
    public class Arc : NCData
    {
        double? _centerX = null;
        double? _centerY = null;
        double? _centerZ = null;

        double? _endpointX = null;
        double? _endpointY = null;
        double? _endpointZ = null;

        double? _radius;


        private ArcType _arcType;

        private string _arcTypeIC;


        public Arc()
        {
            base.SetFunction("ARC");
        }

        public ArcType ArcType
        {
            get { return _arcType; }
            set
            {
                _arcType = value;
                if (value == ArcType.CenterCCW) _arcTypeIC = "CCW,CENTER";
                if (value == ArcType.CenterCW) _arcTypeIC = "CW,CENTER";
                if (value == ArcType.RadiusCCW) _arcTypeIC = "CCW,RADIUS";
                if (value == ArcType.RadiusCW) _arcTypeIC = "CW,RADIUS";
            }
        }

        public double? CenterX
        {
            get { return _centerX; }
            set { _centerX = value; }
        }
        public double? CenterY
        {
            get { return _centerY; }
            set { _centerY = value; }
        }
        public double? CenterZ
        {
            get { return _centerZ; }
            set { _centerZ = value; }
        }

        public double? EndpointX
        {
            get { return _endpointX; }
            set { _endpointX = value; }
        }
        public double? EndpointY
        {
            get { return _endpointY; }
            set { _endpointY = value; }
        }
        public double? EndpointZ
        {
            get { return _endpointZ; }
            set { _endpointZ = value; }
        }

        public double? Radius
        {
            set { _radius = value; }
            get { return _radius; }
        }

        public override string GetInterCode()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.prefix + "INTERPO=ARC," + _arcTypeIC + base.suffix);

            if (_endpointX != null) sb.Append(InterCodeBuilder("GOTO", "X", _endpointX));
            if (_endpointY != null) sb.Append(InterCodeBuilder("GOTO", "Y", _endpointY));
            if (_endpointZ != null) sb.Append(InterCodeBuilder("GOTO", "Z", _endpointZ));

            if (_centerX != null) sb.Append(InterCodeBuilder("CENTER", "X", _centerX));
            if (_centerY != null) sb.Append(InterCodeBuilder("CENTER", "Y", _centerY));
            if (_centerZ != null) sb.Append(InterCodeBuilder("CENTER", "Z", _centerZ));

            if (_radius != null) sb.Append(base.prefix + "RADIUS=" + _radius + base.suffix);

            return sb.ToString().Trim();

        }

        private string InterCodeBuilder(string type, string addr, double? val)
        {
            return base.prefix + type + ":" + addr + "=" + val.ToString() + base.suffix;
        }
    }

    public enum ArcType
    {
        CenterCCW,
        CenterCW,
        RadiusCCW,
        RadiusCW
    }



}

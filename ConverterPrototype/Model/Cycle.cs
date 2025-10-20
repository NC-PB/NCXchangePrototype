using System.Collections.Generic;

namespace ConverterPrototype.Model
{
    internal class Cycle : NCData
    {
        public List<CycleParameter> Parameters;

        private string _cycleType;

        public string CycleType
        {
            get { return _cycleType; }
            set { _cycleType = value; }
        }

        public Cycle()
        {
            Parameters = new List<CycleParameter>();
        }

        public override string GetInterCode()
        {

            string result = "[CYCLE=" + _cycleType + "] ";

            foreach (var parameter in Parameters)
            {
                result += parameter.GetInterCode();
            }
            return result.Trim();
        }
    }

    public static class CycleTypes
    {
        public static readonly string Drill = "DRILL";
        public static readonly string DrillDelay = "DRILL,DELAY";
        public static readonly string DrillDeepHole = "DRILL,DEEP_HOLE";
        public static readonly string Tap = "TAP";
        public static readonly string Ream = "REAM";
        public static readonly string Stop = "STOP";

    }

    public static class CycleParameterText
    {
        public static readonly string CyleDelay = "CYCLE_DELAY";
        public static readonly string CyleDepthIncrement = "CYCLE_DEPTH_INCREMENT";
        public static readonly string CyleSurfaceAltitude = "CYCLE_SURFACE_ALTITUDE";
        public static readonly string CycleDepth = "CYCLE_DEPTH";
        public static readonly string CycleFeedrate = "CYCLE_FEEDRATE";
        public static readonly string CyclePitch = "CYCLE_PITCH";

    }


    public class CycleParameter : NCData
    {

    }

}

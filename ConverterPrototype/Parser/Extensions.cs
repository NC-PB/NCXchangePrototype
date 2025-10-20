using System;

namespace ConverterPrototype.Parser
{
    public static class Extensions
    {
        public static double ToDouble(this string str)
        {

            if (str.Contains(",")) str = str.Replace(",", ".");

            double result;
            if (!double.TryParse(str, out result))
            {
                throw new Exception("Error parsing String to Double: " + str);
            }
            return result;
        }
    }
}

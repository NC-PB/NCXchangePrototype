using System;

namespace ConverterPrototype.Model
{
    public abstract class NCData
    {
        private string _string;
        private double _value;
        private int _digit;
        private string _address;
        private string _function;

        public readonly string prefix = "[";
        public readonly string suffix = "] ";


        public NCData()
        {
            _digit = 3;
        }

        public virtual void SetString(string s)
        {
            _string = s;
        }

        public virtual string GetString()
        {
            return _string;
        }


        public void SetValue(double value)
        {
            _value = value;
        }

        public void SetFunction(string function)
        {
            _function = function;
        }

        public string GetFunction()
        {
            return _function;
        }

        public double GetValue()
        {

            if (Double.IsNaN(_value)) throw new Exception("No Value in _value");


            return Math.Round(_value, _digit);
        }


        public int GetDigit()
        {
            return _digit;
        }
        public void SetDigit(int digit)
        {
            _digit = digit;
        }

        public string GetAddress()
        {
            return _address;
        }

        public void SetAddress(string address)
        {
            _address = address;
        }

        public string GetFormatedString()
        {
            // TODO: Catch missing values and strings.
            //
            string result = _address + GetString() + GetValue();
            return result;
        }

        public virtual string GetInterCode()
        {
            string result = prefix + _function + (_address == null ? "" : ":" + _address) + "=" + (_string ?? _value.ToString()) + suffix;
            return result;
        }



    }
}

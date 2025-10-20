namespace ConverterPrototype.Model
{
    internal class Interpolation : NCData
    {

        private bool _isCycleActive;
        private bool _isRapid;

        public Interpolation()
        {
            base.SetFunction("INTERPO");
            _isCycleActive = false;
            _isRapid = false;
        }

        public Interpolation(bool isCycleActive)
        {
            base.SetFunction("INTERPO");
            this._isCycleActive = isCycleActive;
            this.IsRapid = false;
        }

        public Interpolation(bool isCycleActive, bool isRapid)
        {
            base.SetFunction("INTERPO");
            this._isCycleActive = isCycleActive;
            this._isRapid = isRapid;
        }


        public bool IsCycleActive
        {
            get { return _isCycleActive; }
            set { _isCycleActive = value; }
        }

        public bool IsRapid
        {
            get { return _isRapid; }
            set { _isRapid = value; }
        }


        public override string GetInterCode()
        {
            string result = base.prefix + base.GetFunction() + "=" + (_isRapid ? "RAPID" : "WORK") + (_isCycleActive ? ",CYCLE" : "") + base.suffix;
            return result;
        }

    }
}

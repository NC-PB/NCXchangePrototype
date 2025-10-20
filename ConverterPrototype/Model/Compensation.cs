namespace ConverterPrototype.Model
{
    internal class Compensation : NCData
    {

        public Compensation()
        {
            base.SetFunction("COMPENSATION");
        }

        public void compensationLeft()
        {
            base.SetString("LEFT");
        }

        public void compensationRight()
        {
            base.SetString("RIGHT");
        }

        public void compensationOff()
        {
            base.SetString("OFF");
        }


    }
}

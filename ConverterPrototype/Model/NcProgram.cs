using System.Collections.Generic;

namespace ConverterPrototype.Model
{
    public class NcProgram
    {
        //Programm information
        //
        private string _pgmName;
        private string _pgmComm;

        private List<NcLine> _ncLine;

        public NcProgram()
        {
            _pgmComm = string.Empty;
            _pgmName = string.Empty;
            _ncLine = new List<NcLine>();
        }


        public string PgmComm
        {
            get { return _pgmComm; }
            set { _pgmComm = value; }
        }
        public string PgmName
        {
            get { return _pgmName; }
            set { _pgmName = value; }
        }
        public List<NcLine> NcLine
        {
            get { return _ncLine; }
        }

        public string[] GenerateIntermediateCode()
        {
            List<string> resultList = new List<string>();

            foreach (NcLine line in _ncLine)
            {
                resultList.Add(line.GetIntermediateCode().Trim());
            }

            return resultList.ToArray();
        }



        public void AddNcLine(NcLine line)
        {
            _ncLine.Add(line);
        }

        public void AddNcLine(NCData data)
        {
            NcLine line = new NcLine();
            line.AddNcDataToLine(data);
            _ncLine.Add(line);
        }

        public void AddNcLine(List<NCData> data)
        {
            NcLine line = new NcLine();
            foreach (NCData ncData in data)
            {
                line.AddNcDataToLine(ncData);
            }
            _ncLine.Add(line);
        }
    }
}

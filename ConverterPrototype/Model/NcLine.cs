using System.Collections.Generic;
using System.Text;

namespace ConverterPrototype.Model
{
    public class NcLine
    {
        private List<NCData> _ncDataList;
        private NcPoint _currentPoint;
        private bool _isCycleActive;

        public NcLine()
        {
            _ncDataList = new List<NCData>();
            _isCycleActive = false;
            _currentPoint = new NcPoint();
        }

        public bool IsCycleActive
        {
            get { return _isCycleActive; }
            set { _isCycleActive = value; }
        }

        public NcPoint CurrentPoint
        {
            get { return _currentPoint; }
            set { _currentPoint = value; }
        }

        public List<NCData> NcDataList
        {
            get { return _ncDataList; }
        }

        public string GetIntermediateCode()
        {
            StringBuilder sb = new StringBuilder();

            foreach (NCData data in _ncDataList)
            {
                if (data == null) continue;
                sb.Append(data.GetInterCode());
            }

            return sb.ToString();
        }

        private void UpdateCurrentPoint(NCData data)
        {

            if (data == null) return;

            if (data.GetFunction() == "GOTO")
            {
                switch (data.GetAddress())
                {
                    case "X":
                        _currentPoint.PointX = data.GetValue();
                        break;
                    case "Y":
                        _currentPoint.PointY = data.GetValue();
                        break;
                    case "Z":
                        _currentPoint.PointZ = data.GetValue();
                        break;

                    case "A":
                        _currentPoint.AngleA = data.GetValue();
                        break;
                    case "B":
                        _currentPoint.AngleB = data.GetValue();
                        break;
                    case "C":
                        _currentPoint.AngleC = data.GetValue();
                        break;
                }
            }

            if (data is Cycle)
            {
                Cycle cycle = (Cycle)data;
                foreach (var param in cycle.Parameters)
                {
                    if (param.GetFunction() == "GOTO")
                    {
                        switch (data.GetAddress())
                        {
                            case "X":
                                _currentPoint.PointX = data.GetValue();
                                break;
                            case "Y":
                                _currentPoint.PointY = data.GetValue();
                                break;
                        }
                    }
                }

            }
        }

        public void AddNcDataToLine(NCData data)
        {
            _ncDataList.Add(data);
            UpdateCurrentPoint(data);
        }

        public void AddNcDataToLine(List<NCData> data)
        {
            foreach (var item in data)
            {
                _ncDataList.Add(item);
                UpdateCurrentPoint(item);
            }

        }


        public void AddNcDataToLineBegin(NCData data)
        {
            _ncDataList.Insert(0, data);
            UpdateCurrentPoint(data);
        }


        /// <summary>
        /// Returns the current XYZ and ABC position as a NcPoint
        /// </summary>
        /// <returns></returns>
        public NcPoint GetPoint()
        {
            return _currentPoint;
        }

    }
}

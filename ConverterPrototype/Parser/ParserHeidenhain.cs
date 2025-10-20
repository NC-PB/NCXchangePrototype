using ConverterPrototype.Model;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;

namespace ConverterPrototype.Parser
{
    public class ParserHeidenhain : IParser
    {
        // Regex eypression, use https://regex101.com/ for test and debug
        //
        private static string _regexPattern = @"\b(?!CR|DR|L|^C|CC)([A-Za-z])(-?(MAX|[\d,.]+))\b";

        private Arc _currentArc = null;
        private string[] _cleanedContent;
        private NcProgram _program;


        /// <summary>
        /// Konvert Heidenhain NC-Code to DSL
        /// </summary>
        /// <param name="content"></param>
        /// <returns>DSL</returns>
        /// <exception cref="Exception"></exception>
        public string[] Parse(string[] content)
        {

            _program = new NcProgram();


            //Step 1: Remove line numbering and spaces
            //
            _cleanedContent = PrepareLines(content);


            for (int i = 0; i < _cleanedContent.Length; i++)
            {
                NcLine currentLine = new NcLine();

                string s = _cleanedContent[i].Replace(",", ".");

                s = s.Trim();

                NameValueCollection tokens = RegexHelper(s);



                #region Programme
                if (s.Length == 0)
                    continue;

                if (s.Contains("BEGIN PGM"))
                {
                    int beginIndex = s.IndexOf("BEGIN PGM");
                    int mmIndex = s.IndexOf("MM");

                    string extractedText = s.Substring(beginIndex + 9, mmIndex - beginIndex - 9).Trim();

                    _program.PgmName = extractedText;

                    continue;
                }

                // Stuff to skip
                //
                if (s.Contains("CYCL DEF 247") ||
                   s.Contains("BLK FORM"))
                {
                    continue;
                }


                //Origin
                if (s.Contains("Q339"))
                {
                    string extractedText = GetQParameter(s);

                    Origin ori = new Origin();

                    if (!(int.TryParse(extractedText, out int result)))
                    {
                        throw new Exception("Error parsing Q339");
                    }

                    ori.SetValue(result);
                    _program.AddNcLine(ori);
                    continue;
                }

                //Tool Call and Spindle speed
                if (s.Contains("TOOL CALL"))
                {
                    NcLine line = new NcLine();

                    //Extract tool number
                    string pattern = @"(?<=\bCALL )\d+\b";

                    Match match = Regex.Match(s, pattern);

                    if (match.Success)
                    {

                        ToolCall tc = new ToolCall();
                        tc.SetString(match.Value);

                        //
                        line.AddNcDataToLine(tc);
                    }
                    else
                    {
                        throw new Exception("Error parsing Tool Call");
                    }

                    //Extract spindle speed
                    pattern = @"S(\d+)";

                    match = Regex.Match(s, pattern);

                    if (match.Success)
                    {

                        Rpm rpm = new Rpm();
                        rpm.SetString(match.Groups[1].Value);
                        line.AddNcDataToLine(rpm);
                    }
                    else
                    {
                        throw new Exception("Error parsing Spindle Speed");
                    }

                    _program.AddNcLine(line);
                    continue;

                }

                //Origin shift
                if (s.StartsWith("CYCL DEF 7.0"))
                {
                    Matrix matrix = new Matrix();

                    int indexOfX = _cleanedContent[i + 1].IndexOf("X");
                    string sBuff = _cleanedContent[i + 1].Substring(indexOfX + 1);

                    if (!Double.TryParse(sBuff, out double dBuff)) { throw new Exception("Error parsing X of CYCL DEF 7.1"); }
                    matrix.ShiftX = dBuff;

                    sBuff = _cleanedContent[i + 2].Substring(_cleanedContent[i + 2].IndexOf("Y") + 1);
                    if (!Double.TryParse(sBuff, out dBuff)) { throw new Exception("Error parsing Y of CYCL DEF 7.2"); }
                    matrix.ShiftY = dBuff;

                    sBuff = _cleanedContent[i + 3].Substring(_cleanedContent[i + 3].IndexOf("Z") + 1);
                    if (!Double.TryParse(sBuff, out dBuff)) { throw new Exception("Error parsing Z of CYCL DEF 7.3"); }
                    matrix.ShiftZ = dBuff;

                    i += 3;


                    _program.AddNcLine(matrix);

                    continue;
                }

                if (s.StartsWith("CYCL DEF 200") ||
                    s.StartsWith("CYCL DEF 203") ||
                    s.StartsWith("CYCL DEF 201") ||
                    s.StartsWith("CYCL DEF 207"))
                {
                    Cycle res = ParaseDrillingCycle(ref i);

                    _program.AddNcLine(res);
                    continue;
                }

                #region ARC

                //Arc with radius
                if (s.Contains("CR"))
                {
                    _program.AddNcLine(ParseArcRadius(s));
                    continue;
                }

                //Arc with Center
                if (s.Contains("CC"))
                {
                    ParseArcCenterPoint(s);
                    continue;
                }

                if (s.Contains("C") && _currentArc != null)
                {
                    ParseArcCenter(s);

                    _program.AddNcLine(_currentArc);
                    _currentArc = null;

                    continue;
                }

                #endregion


                //Linear interpolation
                if (s.StartsWith("L"))
                {
                    currentLine.AddNcDataToLine(ParseLineLinarInterpo(s).NcDataList);
                }

                //Feedrate
                if (tokens.AllKeys.Contains("F"))
                {
                    Interpolation interpo = new Interpolation() { IsCycleActive = false};

                    if (tokens.AllKeys.Contains("M") && tokens["M"].Contains("99"))
                    {
                        interpo.IsCycleActive = true; ;
                    }

                    if (tokens["F"] == "MAX")
                    {
                        interpo.IsRapid = true;
                    }
                    else
                    {
                        interpo.IsRapid = false;
                        Feedrate feedrate = new Feedrate();
                        feedrate.SetString(tokens["F"]);

                        currentLine.AddNcDataToLine(feedrate);
                    }
                    currentLine.AddNcDataToLineBegin(interpo);

                }

                //Machine functions
                if (tokens.AllKeys.Contains("M"))
                {
                    var mFunc = tokens["M"].Split(',');

                    foreach (string sBuf in mFunc)
                    {
                        if (sBuf == "99") { continue; }

                        FunctionMachine funcMachine = new FunctionMachine();

                        funcMachine.SetString(sBuf);
                        currentLine.AddNcDataToLine(funcMachine);
                    }
                }

                //Compensation
                if (s.Contains("RR"))
                {
                    Compensation comp = new Compensation();
                    comp.compensationRight();
                    currentLine.AddNcDataToLine(comp);
                }
                if (s.Contains("RL"))
                {
                    Compensation comp = new Compensation();
                    comp.compensationLeft();
                    currentLine.AddNcDataToLine(comp);

                }
                if (s.Contains("R0"))
                {
                    Compensation comp = new Compensation();
                    comp.compensationOff();
                    currentLine.AddNcDataToLine(comp);
                }


                if (s.StartsWith("*"))
                {
                    int hyphenIndex = s.IndexOf('-');
                    string comment = s.Substring(hyphenIndex + 1).Trim();

                    Comment comm = new Comment();
                    comm.SetString(comment);

                    currentLine.AddNcDataToLine(comm);
                }

                if (currentLine.NcDataList.Count == 0) continue;

                _program.AddNcLine(currentLine);

                #endregion

            }

            return _program.GenerateIntermediateCode();

        }


        /// <summary>
        /// Parse Heidenhain NC-Code and converte it to a NcProgram object
        /// </summary>
        /// <param name="content"></param>
        /// <returns>NcProgram</returns>
        public NcProgram ParseToNcProgram(string[] content)
        {
            _ = Parse(content);
            return _program;
        }



        static string[] PrepareLines(string[] input)
        {
            string pattern = @"^\d+\s";

            //Remove line numbers
            string[] cleanedText = new string[input.Length];
            for (int i = 0; i < input.Length; i++)
            {
                cleanedText[i] = (Regex.Replace(input[i], pattern, "")).Trim();
            }

            return cleanedText;
        }



        /// <summary>
        /// Extract the value of a Q-Parameter cycle line as a string
        /// </summary>
        /// <param name="line"></param>
        /// <returns>Value as string</returns>
        private string GetQParameter(string line)
        {
            int startIndex = line.IndexOf("=");
            int endIndex = line.LastIndexOf(";");

            return line.Substring(startIndex + 1, endIndex - startIndex - 1).Trim();
        }

        /// <summary>
        /// Parse a Arc with radius according to the Heidenhain Klartext format
        /// </summary>
        /// <param name="line">Line which contains the Arc</param>
        /// <returns>Final string</returns>
        /// <exception cref="Exception"></exception>
        public Arc ParseArcRadius(string line)
        {
            //string pattern = @"\b(?!CR|DR|L|C|CC)[A-Za-z](-?[\d,.]*)";

            Arc arc = new Arc();

            MatchCollection matches = Regex.Matches(line, _regexPattern);

            NameValueCollection tokens = new NameValueCollection();


            if (line.Contains("DR-")) arc.ArcType = ArcType.RadiusCCW;
            if (line.Contains("DR+")) arc.ArcType = ArcType.RadiusCW;

            foreach (Match match in matches)
            {
                tokens.Add(match.Groups[1].Value, (Double.Parse(match.Groups[2].Value)).ToString());
            }

            foreach (string key in tokens.AllKeys)
            {
                string sValue = tokens[key];


                if (!(double.TryParse(sValue, out double value)))
                {
                    throw new Exception("Error parsing ARC Endpoint");
                }

                //Arc endpoint
                if (key == "X") arc.EndpointX = value;
                if (key == "Y") arc.EndpointY = value;
                if (key == "Z") arc.EndpointZ = value;

                //Arc radius
                if (key == "R") arc.Radius = value;

            }

            return arc;
        }

        public void ParseArcCenter(string line)
        {

            MatchCollection matches = Regex.Matches(line, _regexPattern);

            NameValueCollection tokens = new NameValueCollection();


            if (line.Contains("DR-")) _currentArc.ArcType = ArcType.CenterCCW;
            if (line.Contains("DR+")) _currentArc.ArcType = ArcType.CenterCW;

            foreach (Match match in matches)
            {
                Debug.WriteLine(match.ToString());
                tokens.Add(match.Groups[1].Value, (Double.Parse(match.Groups[2].Value)).ToString());
            }

            foreach (string key in tokens.AllKeys)
            {

                string sValue = tokens[key];

                if (!(double.TryParse(sValue, out double value)))
                {
                    throw new Exception("Error parsing ARC Endpoint");
                }

                //Arc endpoint
                if (key == "X") _currentArc.EndpointX = value;
                if (key == "Y") _currentArc.EndpointY = value;
                if (key == "Z") _currentArc.EndpointZ = value;
            }


        }

        public void ParseArcCenterPoint(string line)
        {
            if (_currentArc == null) _currentArc = new Arc();


            MatchCollection matches = Regex.Matches(line, _regexPattern);

            NameValueCollection tokens = new NameValueCollection();

            foreach (Match match in matches)
            {
                Debug.WriteLine(match.ToString());
                tokens.Add(match.Groups[1].Value, (Double.Parse(match.Groups[2].Value)).ToString());
            }

            foreach (string key in tokens.AllKeys)
            {

                string sValue = tokens[key];

                if (!(double.TryParse(sValue, out double value)))
                {
                    throw new Exception("Error parsing ARC Centerpoint");
                }

                if (key == "X") _currentArc.CenterX = value;
                if (key == "Y") _currentArc.CenterY = value;
                if (key == "Z") _currentArc.CenterZ = value;
            }
        }

        public NcLine ParseLineLinarInterpo(string line)
        {

            NcLine ncLine = new NcLine();

            NameValueCollection tokens = RegexHelper(line);


            string[] axis = { "A", "B", "C", "X", "Y", "Z" };

            foreach (string key in tokens.AllKeys)
            {
                if (tokens[key] == "MAX") continue;

                string sValue = tokens[key];

                if (!(double.TryParse(sValue, out double value)))
                {
                    throw new Exception("Error parsing linear interpolation");
                }

                if (axis.Contains(key))
                {
                    ncLine.AddNcDataToLine(GotoBuilder(key, value));
                    continue;
                }
            }

            return ncLine;

        }

        private NameValueCollection RegexHelper(string line)
        {

            string pattern = _regexPattern;

            MatchCollection matches = Regex.Matches(line, pattern);

            NameValueCollection tokens = new NameValueCollection();

            foreach (Match match in matches)
            {
                Debug.WriteLine(match.ToString());

                if (match.Groups[2].Value == "MAX")
                {
                    tokens.Add(match.Groups[1].Value, match.Groups[2].Value);
                }
                else
                {
                    tokens.Add(match.Groups[1].Value, (Double.Parse(match.Groups[2].Value)).ToString());
                }
            }

            return tokens;
        }

        private Goto GotoBuilder(string addr, double value)
        {
            Goto tGoto = new Goto();
            tGoto.SetAddress(addr);
            tGoto.SetValue(value);
            return tGoto;
        }


        private Cycle ParaseDrillingCycle(ref int index)
        {
            //Regex
            string pattern = @"(Q\d+)=([^;]+)\s*;";
            Regex regex = new Regex(pattern);

            //Cycle data
            Dictionary<string, string> cycleParams = new Dictionary<string, string>();
            Cycle cycle = new Cycle();

            //Store line with CYCLE DEF xxx
            string cycleStartLine = _cleanedContent[index];

            int i = 0;
            index++;

            while (true)
            {
                if (_cleanedContent.Length <= index || !_cleanedContent[index].StartsWith("Q")) break;

                MatchCollection matches = regex.Matches(_cleanedContent[index]);
                foreach (Match match in matches)
                {
                    cycleParams.Add(match.Groups[1].Value, match.Groups[2].Value);
                }

                index++;

                //Security
                i++;
                if (i > 10) break;
            }


            //Drilling
            if (cycleStartLine.Contains("CYCL DEF 200"))
            {
                cycle.CycleType = CycleTypes.Drill;

                //Cycle Depth
                cycle.Parameters.Add(GetCycleDepth(cycleParams));

                //Feedrate
                cycle.Parameters.Add(GetCycleFeedrate(cycleParams));

            }

            //Deep hole drilling
            if (cycleStartLine.Contains("CYCL DEF 203"))
            {
                cycle.CycleType = CycleTypes.DrillDeepHole;

                //Cycle Depth
                cycle.Parameters.Add(GetCycleDepth(cycleParams));

                //Feedrate
                cycle.Parameters.Add(GetCycleFeedrate(cycleParams));

                //Depth increment
                cycle.Parameters.Add(GetCycleDepthIncrement(cycleParams));

            }

            //Tap
            if (cycleStartLine.Contains("CYCL DEF 207"))
            {
                cycle.CycleType = CycleTypes.Tap;

                //Cycle Depth
                cycle.Parameters.Add(GetCycleDepth(cycleParams));

                //Pitch
                cycle.Parameters.Add(GetCyclePitch(cycleParams));
            }


            if (cycleStartLine.Contains("CYCL DEF 201"))
            {
                cycle.CycleType = CycleTypes.Ream;


                //Cycle Depth
                cycle.Parameters.Add(GetCycleDepth(cycleParams));

                //Feedrate
                cycle.Parameters.Add(GetCycleFeedrate(cycleParams));

            }

            return cycle;
        }

        private double CalculateSurfaceAltitude(string secDistance, string surfaceAltitude)
        {
            double secDist = secDistance.ToDouble();
            double surfAlt = surfaceAltitude.ToDouble();

            double newSurfAlt = surfAlt + secDist;

            return newSurfAlt;
        }

        private double CalculateCycleDepth(string surfaceAlt, string cycDepth)
        {
            double surfAlt = surfaceAlt.ToDouble();
            double cycleDpth = cycDepth.ToDouble();

            return surfAlt - cycleDpth;

        }

        private CycleParameter GetCycleDepth(Dictionary<string, string> cycleParams)
        {
            CycleParameter finalDepth = new CycleParameter();
            finalDepth.SetFunction(CycleParameterText.CycleDepth);
            finalDepth.SetValue(CalculateCycleDepth(cycleParams["Q203"], cycleParams["Q201"]));
            return finalDepth;

        }

        private CycleParameter GetCycleFeedrate(Dictionary<string, string> cycleParams)
        {
            CycleParameter feedrate = new CycleParameter();
            feedrate.SetFunction(CycleParameterText.CycleFeedrate);
            feedrate.SetValue(cycleParams["Q206"].ToDouble());
            return feedrate;
        }

        private CycleParameter GetCyclePitch(Dictionary<string, string> cycleParams)
        {
            CycleParameter feedrate = new CycleParameter();
            feedrate.SetFunction(CycleParameterText.CyclePitch);
            feedrate.SetValue(cycleParams["Q239"].ToDouble());
            return feedrate;
        }

        private CycleParameter GetCycleDepthIncrement(Dictionary<string, string> cycleParams)
        {
            CycleParameter DepthIncrement = new CycleParameter();
            DepthIncrement.SetFunction(CycleParameterText.CyleDepthIncrement);
            DepthIncrement.SetValue(cycleParams["Q202"].ToDouble());
            return DepthIncrement;
        }



    }
}

using ConverterPrototype.Model;
using System;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace ConverterPrototype.Parser
{
    public class ParserFanuc : IParser
    {

        private string[] _cleanedContent;
        private NcProgram _program;


        public string[] Parse(string[] content)
        {

            _program = new NcProgram();
            _cleanedContent = PrepareLines(content);



            for (int i = 0; i < _cleanedContent.Length; i++)
            {
                NcLine currentLine = new NcLine();

                string s = _cleanedContent[i];


                #region Programme
                if (s.Length == 0)
                    continue;

                if (s.StartsWith("%"))
                    continue;

                if (s.StartsWith("O"))
                {

                    (string ProgramName, string ProgramComm) pgmData = parseProgramName(s);
                    _program.PgmName = pgmData.ProgramName;
                    _program.PgmComm = pgmData.ProgramComm;

                    continue;
                }
                #endregion

                // COMMENT
                if (s.Contains("("))
                {
                    Comment comment = new Comment();

                    int startIndex = s.IndexOf('(');
                    int endIndex = s.IndexOf(')');

                    string extractedText = s.Substring(startIndex + 1, endIndex - startIndex - 1);
                    comment.SetString(extractedText);
                    currentLine.AddNcDataToLine(comment);

                    //Remove comment from line
                    s = s.Substring(0, startIndex);
                }


                NameValueCollection _tokens = TokenizeLine(s);



                //Matrix
                if (s.StartsWith("G52"))
                {
                    Matrix matrix = new Matrix();
                    foreach (string key in _tokens.AllKeys)
                    {
                        string sValue = _tokens[key];

                        double dValue = 0;
                        double.TryParse(sValue, out dValue);

                        switch (key)
                        {
                            case "X":
                                matrix.ShiftX = dValue;
                                break;
                            case "Y":
                                matrix.ShiftY = dValue;
                                break;
                            case "Z":
                                matrix.ShiftZ = dValue;
                                break;
                        }
                    }
                    _program.AddNcLine(matrix);
                    continue;
                }
                


                #region Drilling Cycles
                if (s.StartsWith("G81"))
                {
                    Cycle cycle = ParseCycle(_tokens);
                    cycle.CycleType = CycleTypes.Drill;
                    _program.AddNcLine(cycle);
                    continue;
                }

                if (s.StartsWith("G82"))
                {
                    Cycle cycle = ParseCycle(_tokens);
                    cycle.CycleType = CycleTypes.DrillDelay;
                    _program.AddNcLine(cycle);
                    continue;
                }

                if (s.StartsWith("G83"))
                {
                    Cycle cycle = ParseCycle(_tokens);
                    cycle.CycleType = CycleTypes.DrillDeepHole;
                    _program.AddNcLine(cycle);
                    continue;
                }

                if (s.StartsWith("G84"))
                {
                    Cycle cycle = ParseCycle(_tokens);
                    cycle.CycleType = CycleTypes.Tap;
                    _program.AddNcLine(cycle);
                    continue;
                }


                if (s.StartsWith("G85"))
                {
                    Cycle cycle = ParseCycle(_tokens);
                    cycle.CycleType = CycleTypes.Ream;
                    _program.AddNcLine(cycle);
                    continue;
                }
                #endregion



                if (_tokens.AllKeys.Contains("G"))
                {
                    var value = _tokens["G"];

                    var nValues = value.Split(',');

                    foreach (string gValue in nValues)
                    {
                        var data = ParseGFunction(ref _tokens, gValue);
                        currentLine.AddNcDataToLine(data);
                    }

                }


                foreach (string key in _tokens.AllKeys)
                {
                    string sValue = _tokens[key];

                    double dValue = 0;
                    double.TryParse(sValue, out dValue);


                    switch (key)
                    {

                        #region Goto
                        case "X":
                        case "Y":
                        case "Z":

                        case "A":
                        case "B":
                        case "C":
                            currentLine.AddNcDataToLine(CreateGoto(key, dValue));
                            break;
                        #endregion

                        case "D":
                            Offset offsetDiam = new Offset();
                            offsetDiam.SetAddress("DIAM");
                            offsetDiam.SetValue(dValue);
                            currentLine.AddNcDataToLine(offsetDiam);
                            break;

                        case "H":
                            Offset offsetLen = new Offset();
                            offsetLen.SetAddress("LEN");
                            offsetLen.SetValue(dValue);
                            currentLine.AddNcDataToLine(offsetLen);
                            break;

                        case "F":
                            Feedrate feedrate = new Feedrate();
                            feedrate.SetValue(dValue);
                            currentLine.AddNcDataToLine(feedrate);
                            break;

                        case "S":
                            Rpm rpm = new Rpm();
                            rpm.SetValue(dValue);
                            currentLine.AddNcDataToLine(rpm);
                            break;

                        case "T":
                            ToolCall toolCall = new ToolCall();
                            toolCall.SetValue(dValue);
                            currentLine.AddNcDataToLine(toolCall);
                            break;


                        case "M":
                            if (dValue == 3)
                            {
                                Spindle spindle = new Spindle() { direction = SpindleRotation.CW };
                                currentLine.AddNcDataToLine(spindle);
                                break;
                            }
                            if (dValue == 4)
                            {
                                Spindle spindle = new Spindle() { direction = SpindleRotation.CCW };
                                currentLine.AddNcDataToLine(spindle);
                                break;
                            }
                            if (dValue == 5)
                            {
                                Spindle spindle = new Spindle() { direction = SpindleRotation.Stop };
                                currentLine.AddNcDataToLine(spindle);

                                break;
                            }
                            FunctionMachine machine = new FunctionMachine();
                            machine.SetValue(dValue);
                            currentLine.AddNcDataToLine(machine);
                            break;
                    }

                }


                if (currentLine.NcDataList.Count == 0) continue;

                _program.AddNcLine(currentLine);

            }

            return _program.GenerateIntermediateCode();

        }

        public NcProgram ParseToNcProgram(string[] content)
        {
            _ = Parse(content); 
            return _program;
        }

        private NCData ParseGFunction(ref NameValueCollection _tokens, string value)
        {
            NCData ncData = null;

            double g = -1;
            double.TryParse(value, out g);
            if (g == -1) throw new Exception("Error extracting value from G-Function:" + value);

            #region Arc
            if (g == 2 || g == 3)
            {
                Arc arc = new Arc();
                if (_tokens.AllKeys.Contains("X"))
                {
                    arc.EndpointX = _tokens["X"].ToDouble();
                    _tokens.Remove("X");
                }
                if (_tokens.AllKeys.Contains("Y"))
                {
                    arc.EndpointY = _tokens["Y"].ToDouble();
                    _tokens.Remove("Y");
                }
                if (_tokens.AllKeys.Contains("Z"))
                {
                    arc.EndpointZ = _tokens["Z"].ToDouble();
                    _tokens.Remove("Z");
                }

                if (_tokens.AllKeys.Contains("R"))
                {

                    arc.ArcType = g == 2 ? ArcType.RadiusCW : ArcType.RadiusCCW;

                    arc.Radius = _tokens["R"].ToDouble();
                    _tokens.Remove("R");
                }
                else
                {
                    arc.ArcType = g == 2 ? ArcType.CenterCW : ArcType.CenterCCW;

                    arc.ArcType = ArcType.CenterCW;
                    if (_tokens.AllKeys.Contains("I"))
                    {
                        arc.CenterX = _tokens["I"].ToDouble();
                        _tokens.Remove("I");
                    }
                    if (_tokens.AllKeys.Contains("J"))
                    {
                        arc.CenterY = _tokens["J"].ToDouble();
                        _tokens.Remove("J");

                    }
                    if (_tokens.AllKeys.Contains("K"))
                    {
                        arc.CenterZ = _tokens["K"].ToDouble();
                        _tokens.Remove("K");
                    }
                }
                return arc;
            }


            #endregion

            #region Interpolation
            if (g == 1)
            {
                Interpolation interpolation = new Interpolation() { IsRapid = false, IsCycleActive = false };
                return interpolation;
            }

            if (g == 0)
            {
                Interpolation interpolation = new Interpolation() { IsRapid = true, IsCycleActive = false };
                return interpolation;
            }
            #endregion

            #region Compensation
            if (g == 40.0)
            {
                Compensation comp = new Compensation();
                comp.compensationOff();
                return comp;
            }
            if (g == 41.0)
            {
                Compensation comp = new Compensation();
                comp.compensationLeft();
                return comp;


            }
            if (g == 42.0)
            {
                Compensation comp = new Compensation();
                comp.compensationRight();
                return comp;

            }
            #endregion

            #region Workplane
            if (g == 17.0)
            {
                Workplane wp = new Workplane();
                wp.SetString("XY+Z");
                return wp;
            }

            if (g == 18.0)
            {
                Workplane wp = new Workplane();
                wp.SetString("XZ+Y");
                return wp;
            }

            if (g == 19.0)
            {
                Workplane wp = new Workplane();
                wp.SetString("YZ+X");
                return wp;
            }
            #endregion


            if (g >= 54 && g <= 59)
            {
                Origin ori = new Origin();
                ori.SetValue(g - 53);
                return ori;
            }

            if (g == 80)
            {
                Cycle cycle = new Cycle() { CycleType = CycleTypes.Stop };
                ncData = cycle;
            }

            return ncData;
        }

        public (string ProgramName, string ProgramComm) parseProgramName(string name)
        {
            const string _pattern = @"O(\d+) \(([^)]+)\)";

            string programNumber;
            string programComment;

            Match match = Regex.Match(name, _pattern);

            if (match.Success)
            {
                programNumber = match.Groups[1].Value;
                programComment = match.Groups[2].Value;

            }
            else
            {
                throw new Exception("Error extracting Program information");
            }

            return (programNumber, programComment);
        }


        public NameValueCollection TokenizeLine(string line)
        {
            const string pattern = @"([A-Za-z])(-?[\d,.]*)";


            string comm = "|";

            if (line.Contains("(") && line.Contains(")"))
            {
                int openParenIndex = line.IndexOf('(');
                int closeParenIndex = line.IndexOf(')');

                comm = line.Substring(openParenIndex + 1, closeParenIndex - openParenIndex - 1);
                line = line.Remove(openParenIndex, closeParenIndex - openParenIndex + 1);
            }


            MatchCollection matches = Regex.Matches(line, pattern);

            NameValueCollection tokens = new NameValueCollection();


            foreach (Match match in matches)
            {
                Debug.WriteLine(match.ToString());
                tokens.Add(match.Groups[1].Value, (Double.Parse(match.Groups[2].Value)).ToString());
            }

            if (comm != "|")
                tokens.Add("Comment", comm);

            return tokens;
        }


        private Goto CreateGoto(string addr, double value)
        {
            Goto _goto = new Goto();
            _goto.SetAddress(addr);
            _goto.SetValue(value);
            return _goto;
        }


        /// <summary>
        /// Remove line numbering Nxxx, and replace , with . and remove trailing whitespace
        /// </summary>
        /// <param name="input">Array to clean</param>
        /// <returns></returns>
        static string[] PrepareLines(string[] input)
        {
            string pattern = @"^N\d+\s";

            string[] cleanedText = new string[input.Length];
            for (int i = 0; i < input.Length; i++)
            {
                cleanedText[i] = (Regex.Replace(input[i], pattern, "")).Trim();
                cleanedText[i] = cleanedText[i].Replace(",", ".");
            }

            return cleanedText;
        }


        Cycle ParseCycle(NameValueCollection tokens)
        {
            Cycle cycle = new Cycle();


            foreach (string key in tokens.Keys)
            {
                switch (key)
                {

                    case "R":
                        CycleParameter parameterR = new CycleParameter();
                        parameterR.SetFunction(CycleParameterText.CyleSurfaceAltitude);
                        parameterR.SetValue(tokens[key].ToDouble());
                        cycle.Parameters.Add(parameterR);
                        break;

                    case "P":
                        CycleParameter parameterP = new CycleParameter();
                        parameterP.SetFunction(CycleParameterText.CyleDelay);
                        parameterP.SetValue(tokens[key].ToDouble());
                        cycle.Parameters.Add(parameterP);
                        break;

                    case "Q":
                        CycleParameter parameterQ = new CycleParameter();
                        parameterQ.SetFunction(CycleParameterText.CyleDepthIncrement);
                        parameterQ.SetValue(tokens[key].ToDouble());
                        cycle.Parameters.Add(parameterQ);
                        break;


                    case "X":
                        CycleParameter parameterX = new CycleParameter();
                        parameterX.SetFunction("GOTO");
                        parameterX.SetAddress("X");
                        parameterX.SetValue(tokens[key].ToDouble());
                        cycle.Parameters.Add(parameterX);
                        break;
                    case "Y":
                        CycleParameter parameterY = new CycleParameter();
                        parameterY.SetFunction("GOTO");
                        parameterY.SetAddress("Y");
                        parameterY.SetValue(tokens[key].ToDouble());
                        cycle.Parameters.Add(parameterY);
                        break;
                    case "Z":
                        CycleParameter parameterZ = new CycleParameter();
                        parameterZ.SetFunction("GOTO");
                        parameterZ.SetAddress("Z");
                        parameterZ.SetValue(tokens[key].ToDouble());
                        cycle.Parameters.Add(parameterZ);
                        break;
                    case "F":
                        CycleParameter parameterF = new CycleParameter();
                        parameterF.SetFunction("FEEDRATE");
                        parameterF.SetValue(tokens[key].ToDouble());
                        cycle.Parameters.Add(parameterF);
                        break;


                    default:
                        break;
                }
            }
            return cycle;
        }

    }





}

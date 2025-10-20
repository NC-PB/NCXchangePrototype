using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;

namespace ConverterPrototype.Parser.Tests
{
    [TestClass()]
    public class ParserFanucTests
    {
        [TestMethod()]
        public void parseProgramNameTest()
        {
            string programName = "O1234 (Program Name)";

            ParserFanuc parser = new ParserFanuc();
            string res = parser.parseProgramName(programName).ProgramName;
            string comm = parser.parseProgramName(programName).ProgramComm;
            Assert.AreEqual("1234", res);
            Assert.AreEqual("Program Name", comm);

        }

        [TestMethod()]
        public void TokenizeLineTest()
        {
            ParserFanuc parser = new ParserFanuc();


            string line = "G1 X0.005 Y.554 Z-0.55 M3 S1000 F1000 M8";


            NameValueCollection tokens = new NameValueCollection();

            tokens.Add("G", "1");
            tokens.Add("X", "0.005");
            tokens.Add("Y", "0.554");
            tokens.Add("Z", "-0.55");
            tokens.Add("M", "3");
            tokens.Add("S", "1000");
            tokens.Add("F", "1000");
            tokens.Add("M", "8");


            var res = parser.TokenizeLine(line);

            Assert.AreEqual(true, CompareDictionary(tokens, res));


        }


        //Compare two dictionary, if equal return true
        public bool CompareDictionary(Dictionary<string, double> dict1, Dictionary<string, double> dict2)
        {
            if (dict1.Count != dict2.Count)
                return false;

            foreach (KeyValuePair<string, double> pair in dict1)
            {
                if (!dict2.ContainsKey(pair.Key))
                    return false;

                if (dict2[pair.Key] != pair.Value)
                    return false;
            }

            return true;
        }

        //Compare two NameValueCollection, return true if equal, false if not
        public bool CompareDictionary(NameValueCollection dict1, NameValueCollection dict2)
        {
            //write all key values of dict1 in Debug console
            foreach (string key in dict1)
            {
                Debug.WriteLine("Key: " + key + " Value: " + dict1[key]);
            }
            Debug.WriteLine("----------------------------------------");
            foreach (string key in dict2)
            {
                Debug.WriteLine("Key: " + key + " Value: " + dict2[key]);
            }



            if (dict1.Count != dict2.Count)
                return false;

            foreach (string key in dict1)
            {
                if (!dict2.AllKeys.Contains(key))
                    return false;

                if (dict2[key] != dict1[key])
                    return false;
            }

            return true;
        }

        [TestMethod()]
        public void parseTokensTest()
        {
            ParserFanuc parser = new ParserFanuc();
            string[] cont = { "X10 F100" };
            var res2 = parser.Parse(cont).CreateStringFromArray();

            string result = "[GOTO:X=10] [FEEDRATE=100]";

            Assert.AreEqual(result, res2);

        }

        [TestMethod()]
        public void parseTokensTest1()
        {
            ParserFanuc parser = new ParserFanuc();
            string[] cont = { "F100" };
            var s = parser.Parse(cont).CreateStringFromArray();
            Assert.AreEqual("[FEEDRATE=100]", s);
        }


        [TestMethod()]
        public void parseTokensTest2()
        {
            ParserFanuc parser = new ParserFanuc();

            string[] cont = { "G81 X10 Y22.2 F100" };

            var s = parser.Parse(cont).CreateStringFromArray();

            Debug.WriteLine(s);
            Assert.AreEqual("[CYCLE=DRILL] [GOTO:X=10] [GOTO:Y=22.2] [FEEDRATE=100]", s);

        }

        [TestMethod()]
        public void parseTokensTest3()
        {
            ParserFanuc parser = new ParserFanuc();

            string[] cont = { "G1 X10 Y22.2 F100 H10" };

            string s = parser.Parse(cont).CreateStringFromArray();
            Assert.AreEqual("[INTERPO=WORK] [GOTO:X=10] [GOTO:Y=22.2] [FEEDRATE=100] [OFFSET:LEN=10]", s);

        }

        [TestMethod()]
        public void parseTokensTestDrillingG81()
        {
            ParserFanuc parser = new ParserFanuc();
            string[] cont = { "G81 X10 Y22.2 F100" };
            var s = parser.Parse(cont).CreateStringFromArray();
            Assert.AreEqual("[CYCLE=DRILL] [GOTO:X=10] [GOTO:Y=22.2] [FEEDRATE=100]", s);
        }


        [TestMethod()]
        public void parseTokensTestDrillingG82()
        {
            ParserFanuc parser = new ParserFanuc();

            string[] cont = {"G82 X10 Y22.2 P200 F100"};

            string result = parser.Parse(cont).CreateStringFromArray();

            Assert.AreEqual("[CYCLE=DRILL,DELAY] [GOTO:X=10] [GOTO:Y=22.2] [CYCLE_DELAY=200] [FEEDRATE=100]", result);

        }



        [TestMethod()]
        public void parseTokensTestDrillingG83()
        {
            ParserFanuc parser = new ParserFanuc();
            string[] cont = { "G83 X10 Y22.2 P200 Q3.5 F100" };

            var s = parser.Parse(cont).CreateStringFromArray();

            Assert.AreEqual("[CYCLE=DRILL,DEEP_HOLE] [GOTO:X=10] [GOTO:Y=22.2] [CYCLE_DELAY=200] [CYCLE_DEPTH_INCREMENT=3.5] [FEEDRATE=100]", s);

        }



        [TestMethod()]
        public void parseTokensTestDrillingG84()
        {
            ParserFanuc parser = new ParserFanuc();

            string[] cont = { "G84 X10 Y22.2 P200 F100" };

            var s = parser.Parse(cont).CreateStringFromArray();

            Assert.AreEqual("[CYCLE=TAP] [GOTO:X=10] [GOTO:Y=22.2] [CYCLE_DELAY=200] [FEEDRATE=100]", s);

        }


        [TestMethod()]
        public void parseTokensTestDrillingG85()
        {
            ParserFanuc parser = new ParserFanuc();

            string[] cont = { "G85 X10 Y22.2 F100" };

            var s = parser.Parse(cont).CreateStringFromArray();
            Assert.AreEqual("[CYCLE=REAM] [GOTO:X=10] [GOTO:Y=22.2] [FEEDRATE=100]", s);
        }

        [TestMethod()]
        public void ParseTest()
        {
            ParserFanuc parser = new ParserFanuc();

            string[] lines = { "G0 X10", "G1 Z50" };


            string target = "[INTERPO=RAPID] [GOTO:X=10]" + Environment.NewLine + "[INTERPO=WORK] [GOTO:Z=50]";

            var parsed = parser.Parse(lines).CreateStringFromArray();

            Assert.AreEqual(target, parsed);


        }
    }

}
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ConverterPrototype.Parser.Tests
{
    [TestClass()]
    public class ParserHeidenhainTests
    {


        [TestMethod()]
        public void ParseArcRadiusTest()
        {
            ParserHeidenhain hhParser = new ParserHeidenhain();

            var s = hhParser.ParseArcRadius(("36 CR X49,466 Y69,993 R20 DR+").Replace(",", "."));

            Assert.AreEqual("[INTERPO=ARC,CW,RADIUS] [GOTO:X=49.466] [GOTO:Y=69.993] [RADIUS=20]", s);
        }

        [TestMethod()]

        public void ParseArcCenterTest()
        {
            ParserHeidenhain hhParser = new ParserHeidenhain();

            hhParser.ParseArcCenterPoint("34 CC X50 Y50");

            hhParser.ParseArcCenter("35 C X70 Y50 DR+");

            //string result = hhParser.currentArc.GetInterCode();

            //Assert.AreEqual("[INTERPO=ARC,CW,CENTER] [GOTO:X=70] [GOTO:Y=50] [CENTER:X=50] [CENTER:Y=50]", result);
        }

        [TestMethod()]
        public void ParseLineLinarInterpoTest()
        {
            ParserHeidenhain hhParser = new ParserHeidenhain();
            string[] content = { "77 L X11.833 Y76.551 Z78.996" };

            string result = hhParser.Parse(content).CreateStringFromArray();

            Assert.AreEqual("[GOTO:X=11.833] [GOTO:Y=76.551] [GOTO:Z=78.996]", result);
        }



        [TestMethod()]
        public void ParseTestToolCall()
        {
            ParserHeidenhain hhParser = new ParserHeidenhain();
            string[] stringToParse = { "TOOL CALL 1 Z S2000" };
            string parserResult = hhParser.Parse(stringToParse).CreateStringFromArray().Trim();
            string result = "[TOOL_CALL=1] [RPM=2000]";
            Assert.AreEqual(result, parserResult);
        }


        [TestMethod()]
        public void ParseTestCycleDrill()
        {
            ParserHeidenhain hhParser = new ParserHeidenhain();


            string cycleText = @"11 CYCL DEF 200 BOHREN ~
Q200 = 5; SICHERHEITSABSTAND ~
Q201 = -21,732; TIEFE ~
Q206 = 565; VORSCHUBTYP FUR TAUCHEN ~
Q202 = 21,732; TIEFENZUSTELLUNG ~
Q210 = 0; VERWEILZEIT AN HOCHSTEM PUNKT ~
Q203 = 0; OBERFLACHENKOORDINATE ~
Q204 = 5; 2.SICHERHEITSABSTAND ~
Q211 = 0; VERWEILZEIT AN TIEFSTEM PUNKT";


            string[] stringToParse = cycleText.Split('\n');
            string[] parserResult = hhParser.Parse(stringToParse);

            string result = "  ";

            Assert.AreEqual(result, parserResult.CreateStringFromArray());
        }








    }

    public static class TestExtensions
    {
        public static string CreateStringFromArray(this string[] array)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var item in array) { sb.Append(item.Trim()); sb.AppendLine(); }
            return sb.ToString().Trim();
        }
    }
}
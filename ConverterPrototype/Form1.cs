using ConverterPrototype.Analytics;
using ConverterPrototype.Parser;
using System;
using System.Collections;
using System.Data;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace ConverterPrototype
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {


            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string[] content = System.IO.File.ReadAllLines(openFileDialog1.FileName);



                Thread contentThread = new Thread(DoSomething);
                contentThread.Start(content);

                Thread convertThread = new Thread(ParseContent);
                convertThread.Start(content);
            }

        }


        private void DoSomething(object obj)
        {
            string[] cont = ((IEnumerable)obj).Cast<object>()
                                 .Select(x => x.ToString())
                                 .ToArray();

            for (int i = 0; i < cont.Length; i++)
            {
                cont[i].Trim();
                cont[i] = cont[i] + Environment.NewLine;

            }


            Action updateTextBoxAction = () => textBox1.Text = String.Concat(cont);

            if (textBox1.InvokeRequired)
            {
                textBox1.Invoke(updateTextBoxAction);
            }
            else
            {
                updateTextBoxAction();
            }





        }

        private void ParseContent(object obj)
        {
            string[] cont = ((IEnumerable)obj).Cast<object>()
                     .Select(x => x.ToString())
                     .ToArray();


            IParser parser;

            if (cont[0].Contains("PGM"))
            {
                parser = new ParserHeidenhain();
            }
            else
            {
                parser = new ParserFanuc();
            }



            string[] res = parser.Parse(cont);

            //for loop over res
            for (int i = 0; i < res.Length; i++)
            {
                res[i].Trim();
                res[i] += Environment.NewLine;
            }




            Action updateTextBoxAction = () => textBox2.Text = String.Concat(res);

            if (textBox2.InvokeRequired)
            {
                textBox2.Invoke(updateTextBoxAction);
            }
            else
            {
                updateTextBoxAction();
            }

        }



        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string[] lines = textBoxAnalyse.Lines;

            string selectedControl = comboBox2.SelectedItem.ToString();

            IParser parser;

            if (selectedControl == "Heidenhain")
            {
                parser = new ParserHeidenhain();
            }
            else
            {
                parser = new ParserFanuc();
            }


            var result = parser.ParseToNcProgram(lines);

            PointToPoint pointToPoint = new PointToPoint();

            var s = pointToPoint.CalcPointToPoint(result);


            textBoxAnalyticsResult.Lines = s.Select(d => d.ToString()).ToArray();
            

        }

        private void button5_Click(object sender, EventArgs e)
        {
            string[] lines = textBoxAnalyse.Lines;

            string selectedControl = comboBox2.SelectedItem.ToString();

            IParser parser;

            if (selectedControl == "Heidenhain")
            {
                parser = new ParserHeidenhain();
            }
            else
            {
                parser = new ParserFanuc();
            }


            var result = parser.ParseToNcProgram(lines);

            AngularVariation angularVari = new AngularVariation();

            var s = angularVari.CalcAngularVariation(result);


            textBoxAnalyticsResult.Lines = s.Select(d => d.ToString()).ToArray();

        }
    }
}

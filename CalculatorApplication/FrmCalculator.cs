using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculatorApplication
{
    public partial class FrmCalculator : Form
    {
        public string[] Operators = {"+", "-", "*", "/"}; //Array for inserting items inside the combobox

        CalculatorClass cal; //Declare CalculatorClass variable named cal
        double num1, num2;

        
        public FrmCalculator()
        {
            InitializeComponent();
            InitializePixelFont();
            projectTitleLabel.Font = new Font(projectTitleLabel.Font.FontFamily, 18, FontStyle.Bold);
            cbOperator.Items.AddRange(Operators);
            cal = new CalculatorClass(); //Initialilze CalculatorClass variable
        }
        
        private void btnEqual_Click(object sender, EventArgs e)
        {
            num1 =  Convert.ToDouble(txtBoxInput1.Text);
            num2 = Convert.ToDouble(txtBoxInput2.Text);

            if(cbOperator.Text == Operators[0]) //If combobox text is equals to + the block of code will execute
            {
                cal.CalculateEvent += new Formula<double>(cal.GetSum);
                lblDisplayTotal.Text = cal.GetSum(num1, num2).ToString();
                cal.CalculateEvent -= new Formula<double>(cal.GetSum);
            }else if(cbOperator.Text == Operators[1]) //If combobox text is equals to - the block of code will execute
            {
                cal.CalculateEvent += new Formula<double>(cal.GetDifference);
                lblDisplayTotal.Text = cal.GetDifference(num1, num2).ToString();
                cal.CalculateEvent -= new Formula<double>(cal.GetDifference);
            }else if(cbOperator.Text == Operators[2]) //If combobox text is equals to * the block of code will execute
            {
                cal.CalculateEvent += new Formula<double>(cal.GetProduct);
                lblDisplayTotal.Text = cal.GetProduct(num1, num2).ToString();
                cal.CalculateEvent -= new Formula<double>(cal.GetProduct);
            }
            else if(cbOperator.Text == Operators[3]) //If combobox text is equals to / the block of code will execute
            {
                cal.CalculateEvent += new Formula<double>(cal.GetQuotient);
                lblDisplayTotal.Text = cal.GetQuotient(num1, num2).ToString();
                cal.CalculateEvent -= new Formula<double>(cal.GetQuotient);
            }
        }

        public delegate T Formula<T>(T arg1, T arg2); //Declare delegate
        public class CalculatorClass
        {
            public Formula<double> number; //Initialize delegate

            public event Formula<double> CalculateEvent
            {
                add
                {
                    Console.WriteLine("Added the Delegate");
                    number += value;
                }
                remove
                {
                    Console.WriteLine("Removed the Delegate");
                    number -= value;
                }
            }

            public double GetSum(double num1, double num2)
            {
                return num1 + num2;
            }

            public double GetDifference(double num1, double num2)
            {
                return num1 - num2;
            }

            public double GetProduct(double num1, double num2)
            {
                return num1 * num2;
            }

            public double GetQuotient(double num1, double num2)
            {
                return num1 / num2;
            }
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void InitializePixelFont() //adds custom font to the form
        {
            PrivateFontCollection pfc = new PrivateFontCollection();
            string fontFilePath = Path.Combine(Application.StartupPath, "Pixelify_Sans", "static", "PixelifySans-Regular.ttf");
            pfc.AddFontFile(fontFilePath);
            foreach (Control c in this.Controls)
            {
                c.Font = new Font(pfc.Families[0], 15, FontStyle.Regular);
            }
        }

    }
}

// I've been trying to change the button names to relfect the number shown but everytime I tried changing names,
// I was thrown error messages with no way to go back, which made me start over.......

using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Assignment4._1._2
{
    public partial class Form1 : Form
    {
        double firstNumber;
        string operation;

        public Form1()
        {
            InitializeComponent();
        }

        private void button11_Click(object sender, EventArgs e) // 1
        {
            if (txtDisplay.Text == "0" && txtDisplay.Text != null)
            {
                txtDisplay.Text = "1";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "1";
            }
        }

        private void btn2_Click(object sender, EventArgs e) // 2
        {
            if (txtDisplay.Text == "0" && txtDisplay.Text != null)
            {
                txtDisplay.Text = "2";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "2";
            }
        }

        private void button13_Click(object sender, EventArgs e) // 3
        {
            if (txtDisplay.Text == "0" && txtDisplay.Text != null)
            {
                txtDisplay.Text = "3";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "3";
            }
        }

        private void button6_Click(object sender, EventArgs e) // 4
        {
            if (txtDisplay.Text == "0" && txtDisplay.Text != null)
            {
                txtDisplay.Text = "4";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "4";
            }
        }

        private void button7_Click(object sender, EventArgs e) // 5
        {
            if (txtDisplay.Text == "0" && txtDisplay.Text != null) 
            {
                txtDisplay.Text = "5";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "5";
            }
        }

        private void button8_Click(object sender, EventArgs e) // 6
        {
            if (txtDisplay.Text == "0" && txtDisplay.Text != null)
            {
                txtDisplay.Text = "6";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "6";
            }
        }

        private void button1_Click(object sender, EventArgs e) // 7
        {
            if (txtDisplay.Text == "0" && txtDisplay.Text != null)
            {
                txtDisplay.Text = "7";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "7";
            }
        }

        private void button2_Click(object sender, EventArgs e) // 8
        {
            if (txtDisplay.Text == "0" && txtDisplay.Text != null)
            {
                txtDisplay.Text = "8";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "8";
            }
        }

        private void button3_Click(object sender, EventArgs e) // 9
        {
            if (txtDisplay.Text == "0" && txtDisplay.Text != null)
            {
                txtDisplay.Text = "9";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "9";
            }
        }

        private void button17_Click(object sender, EventArgs e) // 0
        {
            txtDisplay.Text = txtDisplay.Text + "0";
        }

        private void button19_Click(object sender, EventArgs e) // +
        {
            firstNumber = Convert.ToDouble(txtDisplay.Text);
            txtDisplay.Text = "0";
            operation = "+";
        }

        private void button14_Click(object sender, EventArgs e) // -
        {
            firstNumber = Convert.ToDouble(txtDisplay.Text);
            txtDisplay.Text = "0";
            operation = "-";
        }

        private void button9_Click(object sender, EventArgs e) // *
        {
            firstNumber = Convert.ToDouble(txtDisplay.Text);
            txtDisplay.Text = "0";
            operation = "*";
        }

        private void button4_Click(object sender, EventArgs e) // /
        {
            firstNumber = Convert.ToDouble(txtDisplay.Text);
            txtDisplay.Text = "0";
            operation = "/";
        }

        private void button16_Click(object sender, EventArgs e) // clear
        {
            txtDisplay.Text = "0";
        }

        private void button5_Click(object sender, EventArgs e) // .
        {
            txtDisplay.Text = txtDisplay.Text + ".";
        }

        private void button18_Click(object sender, EventArgs e) // =
        {
            double secondNumber;
            double Result;

            secondNumber = Convert.ToDouble(txtDisplay.Text);
            Math math = new Math();

            switch (operation)
            {
                case "+":
                    Result = math.Add(firstNumber, secondNumber);
                    txtDisplay.Text = Convert.ToString(Result);
                    firstNumber = Result;
                    break;
                case "-":
                    Result = math.Subtract(firstNumber, secondNumber);
                    txtDisplay.Text = Convert.ToString(Result);
                    firstNumber = Result;
                    break;
                case "*":
                    Result = math.Multiply(firstNumber, secondNumber);
                    txtDisplay.Text = Convert.ToString(Result);
                    firstNumber = Result;
                    break;
                case "/":
                    Result = math.Divide(firstNumber, secondNumber);
                    txtDisplay.Text = Convert.ToString(Result);
                    firstNumber = Result;
                    break;
            }
            //    if (operation == "+")
            //{
            //    Result = math.Add(firstNumber, secondNumber);
            //    txtDisplay.Text = Convert.ToString(Result);
            //    firstNumber = Result;
            //}
            //if (operation == "-")
            //{
            //    Result = math.Subtract(firstNumber, secondNumber);
            //    txtDisplay.Text = Convert.ToString(Result);
            //    firstNumber = Result;
            //}
            //if (operation == "*")
            //{
            //    Result = math.Multiply(firstNumber, secondNumber);
            //    txtDisplay.Text = Convert.ToString(Result);
            //    firstNumber = Result;
            //}
            //if (operation == "/")
            //{
            //    Result = math.Divide(firstNumber, secondNumber);
            //    txtDisplay.Text = Convert.ToString(Result);
            //    firstNumber = Result;
            //}
        }
    }


}

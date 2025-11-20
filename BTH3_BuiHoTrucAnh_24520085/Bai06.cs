using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTH3_BuiHoTrucAnh_24520085
{
    public partial class Bai06 : Form
    {
        private TextBox txtDisplay;
        private double firstNumber = 0;
        private double memory = 0;
        private string currentOperation = "";
        private bool isOperationClicked = false;
        public Bai06()
        {
            InitializeComponent();

            this.Text = "Windows Style Calculator";
            this.Size = new Size(430, 350);
            this.BackColor = Color.Gray;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            txtDisplay = new TextBox
            {
                Location = new Point(10, 40),
                Width = 385,
                Height = 40,
                Font = new Font("Arial", 20),
                TextAlign = HorizontalAlignment.Right,
                ReadOnly = true
            };
            this.Controls.Add(txtDisplay);

            string[] buttons = new string[]
            {
                " ","Bspace","CE","C",
                "MC", "7", "8", "9", "/", "sqrt",
                "MR", "4", "5", "6", "*", "%",
                "MS", "1", "2", "3", "-", "1/x",
                "M+", "0", "+/-", ".", "+", "="
            };

            int x = 10, y = 80;
            int btnWidthFirstRow = 93; 
            int btnWidthOther = 60;    
            int btnHeight = 40;
            int count = 0;

            foreach (string btnText in buttons)
            {
                int btnWidth = (count < 4) ? btnWidthFirstRow : btnWidthOther;

                Button btn = new Button
                {
                    BackColor = Color.White,
                    Text = btnText,
                    Size = new Size(btnWidth, btnHeight),
                    Location = new Point(x, y),
                    Font = new Font("Arial", 12)
                };

                btn.Click += Button_Click;
                this.Controls.Add(btn);

                x += btnWidth + 5;
                count++;

                if (count <= 4 && count % 4 == 0)
                {
                    x = 10;
                    y += btnHeight + 5;
                }

                if (count > 4 && (count - 4) % 6 == 0)
                {
                    x = 10;
                    y += btnHeight + 5;
                }
            }

        }
        private void Button_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string text = btn.Text;

            double number;
            if (double.TryParse(text, out number) || text == ".")
            {
                if (isOperationClicked)
                {
                    txtDisplay.Text = "";
                    isOperationClicked = false;
                }
                if (text == "." && txtDisplay.Text.Contains("."))
                    return;
                txtDisplay.Text += text;
            }
            else
            {
                switch (text)
                {
                    case "C":
                        txtDisplay.Text = "";
                        firstNumber = 0;
                        currentOperation = "";
                        break;
                    case "CE":
                        txtDisplay.Text = "";
                        break;
                    case "Bspace":
                        if (txtDisplay.Text.Length > 0)
                            txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
                        break;
                    case "+/-":
                        if (double.TryParse(txtDisplay.Text, out double val))
                            txtDisplay.Text = (-val).ToString();
                        break;
                    case "MC":
                        memory = 0;
                        break;
                    case "MR":
                        txtDisplay.Text = memory.ToString();
                        break;
                    case "MS":
                        if (double.TryParse(txtDisplay.Text, out double ms))
                            memory = ms;
                        break;
                    case "M+":
                        if (double.TryParse(txtDisplay.Text, out double mp))
                            memory += mp;
                        break;
                    case "sqrt":
                        if (double.TryParse(txtDisplay.Text, out double sq))
                        {
                            if (sq >= 0)
                                txtDisplay.Text = Math.Sqrt(sq).ToString();
                            else
                                MessageBox.Show("Số âm không hợp lệ với sqrt!");
                        }
                        break;
                    case "%":
                        if (double.TryParse(txtDisplay.Text, out double per))
                        {
                            txtDisplay.Text = (per / 100).ToString();
                        }
                        break;
                    case "1/x":
                        if (double.TryParse(txtDisplay.Text, out double recip))
                        {
                            if (recip != 0)
                                txtDisplay.Text = (1 / recip).ToString();
                            else
                                MessageBox.Show("Không thể chia cho 0!");
                        }
                        break;
                    case "=":
                        if (double.TryParse(txtDisplay.Text, out double secondNumber))
                        {
                            double result = 0;
                            switch (currentOperation)
                            {
                                case "+": result = firstNumber + secondNumber; break;
                                case "-": result = firstNumber - secondNumber; break;
                                case "*": result = firstNumber * secondNumber; break;
                                case "/":
                                    if (secondNumber != 0)
                                        result = firstNumber / secondNumber;
                                    else
                                    {
                                        MessageBox.Show("Không thể chia cho 0!");
                                        return;
                                    }
                                    break;
                            }
                            txtDisplay.Text = result.ToString();
                            currentOperation = "";
                        }
                        break;
                    default:
                        if (double.TryParse(txtDisplay.Text, out double num))
                        {
                            firstNumber = num;
                            currentOperation = text;
                            isOperationClicked = true;
                        }
                        break;

                }
            }
            
        }
    }
}

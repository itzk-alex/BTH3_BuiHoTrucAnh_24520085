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
    public partial class Bai05 : Form
    {
        private TextBox txtNum1, txtNum2, txtAnswer;
        private Button btnAdd, btnSubtract, btnMultiply, btnDivide;
        private Label lblNum1, lblNum2, lblAnswer;
        public Bai05()
        {
            InitializeComponent();
            this.Text = "Simple Calculator";
            this.Size = new Size(400, 300);

            lblNum1 = new Label
            {
                Text = "Number 1:",
                Location = new Point(100,50)
            };
            this.Controls.Add(lblNum1);

            lblNum2 = new Label
            {
                Text = "Number 2:",
                Location = new Point(100, 100)
            };
            this.Controls.Add(lblNum2);

            lblAnswer = new Label
            {
                Text = "Answer:",
                Location = new Point(50, 180),
                Size = new Size(50,50)
            };
            this.Controls.Add(lblAnswer);

            txtNum1 = new TextBox
            {
                Location = new Point(200, 50),
                Width = 100
            };
            this.Controls.Add(txtNum1);

            txtNum2 = new TextBox
            {
                Location = new Point(200, 100),
                Width = 100
            };
            this.Controls.Add(txtNum2);

            txtAnswer = new TextBox
            {
                Location = new Point(100, 180),
                Width = 200
            };
            this.Controls.Add(txtAnswer);

            btnAdd = new Button
            {
                Text = "+",
                Location = new Point(100, 130),
                Size = new Size(40, 40)
            };
            this.Controls.Add(btnAdd);
            btnAdd.Click += BtnAdd_Click;

            btnSubtract = new Button
            {
                Text = "-",
                Location = new Point(150, 130),
                Size = new Size(40, 40)
            };
            this.Controls.Add(btnSubtract);
            btnSubtract.Click += BtnSubtract_Click;

            btnMultiply = new Button
            {
                Text = "*",
                Location = new Point(200, 130),
                Size = new Size(40, 40)
            };
            this.Controls.Add(btnMultiply);
            btnMultiply.Click += BtnMultiply_Click;

            btnDivide = new Button
            {
                Text = "/",
                Location = new Point(250, 130),
                Size = new Size(40, 40)
            };
            this.Controls.Add(btnDivide);
            btnDivide.Click += BtnDivide_Click;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtNum2.Text, out double a) && double.TryParse(txtNum1.Text, out double b))
                txtAnswer.Text = (a+b).ToString();
            else
                MessageBox.Show("Vui lòng nhập số hợp lệ!");
        }

        private void BtnSubtract_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtNum1.Text, out double a) && double.TryParse(txtNum2.Text, out double b))
                txtAnswer.Text = (a - b).ToString();
            else
                MessageBox.Show("Vui lòng nhập số hợp lệ!");
        }

        private void BtnMultiply_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtNum1.Text, out double a) && double.TryParse(txtNum2.Text, out double b))
                txtAnswer.Text = (a * b).ToString();
            else
                MessageBox.Show("Vui lòng nhập số hợp lệ!");
        }

        private void BtnDivide_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtNum1.Text, out double a) && double.TryParse(txtNum2.Text, out double b))
            {
                if (b != 0)
                    txtAnswer.Text = (a / b).ToString();
                else
                    MessageBox.Show("Không thể chia cho 0!");
            }
            else
                MessageBox.Show("Vui lòng nhập số hợp lệ!");
        }

    }

}
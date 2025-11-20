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
    public partial class Bai07 : Form
    {
        private TextBox txtManAnh;
        private TextBox txtThanhTien;
        private Button btnChon, btnHuyBo, btnKetThuc;
        private Label lblThanhTien;
        private int[] giaVe;
        public Bai07()
        {
            InitializeComponent();

            this.Text = "Bán vé rạp chiếu bóng";
            this.Font = new Font("Arial", 16, FontStyle.Bold);
            this.Size = new Size(500, 500);
            this.BackColor = Color.White;
            TaoGhe();


            txtManAnh = new TextBox
            {
                Text = "MÀN ẢNH",
                ForeColor = Color.Orange,
                Location = new Point(20, 10),
                Width = 425,
                Height = 200,
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                TextAlign = HorizontalAlignment.Center
            };
            this.Controls.Add(txtManAnh);

            txtThanhTien = new TextBox
            {
                Location = new Point(150, 345),
                Size = new Size(200, 50)
            };
            this.Controls.Add(txtThanhTien);
            lblThanhTien = new Label
            {
                Text = "Thành Tiền:",
                Size = new Size(100, 30),
                Font = new Font("Arial", 12),
                Location = new Point(35, 345)
            };
            this.Controls.Add(lblThanhTien);
            btnChon = new Button
            {
                Text = "Chọn",
                Font = new Font("Arial", 12),
                Size = new Size(100, 50),
                Location = new Point(35, 400)
            };
            this.Controls.Add(btnChon);
            btnChon.Click += BtnChon_Click;

            btnHuyBo = new Button
            {
                Text = "Hủy bỏ",
                Font = new Font("Arial", 12),
                Size = new Size(100, 50),
                Location = new Point(150, 400)
            };
            this.Controls.Add(btnHuyBo);
            btnHuyBo.Click += BtnHuyBo_Click;

            btnKetThuc = new Button
            {
                Text = "Kết thúc",
                Font = new Font("Arial", 12),
                Size = new Size(100, 50),
                Location = new Point(265, 400)
            };
            this.Controls.Add(btnKetThuc);
            btnKetThuc.Click += BtnKetThuc_Click;
        }

            private void CapNhatThanhTien()
        {
            int tong = 0;
            foreach (Control c in this.Controls)
            {
                if (c is Button btn && btn.BackColor == Color.Blue)
                    tong += (int)btn.Tag;
            }
            txtThanhTien.Text = tong.ToString();
        }
        private void BtnChon_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is Button btn && btn.BackColor == Color.Blue)
                    btn.BackColor = Color.Yellow; 
            }
            CapNhatThanhTien();
            MessageBox.Show("Bạn đã chọn ghế thành công!", "Thông báo");
        }
        private void BtnHuyBo_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is Button btn && btn.BackColor == Color.Blue)
                    btn.BackColor = Color.White; 
            }
            txtThanhTien.Text = "0";
        }
        private void BtnKetThuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TaoGhe()
       {
            int xStart = 50, yStart = 100;
            int btnWidth = 60, btnHeight = 60;
            int rows = 3, cols = 5;

            giaVe = new int[15];
            for (int i = 0; i < 15; i++)
            {
                if (i < 5) giaVe[i] = 5000;       
                else if (i < 10) giaVe[i] = 6500; 
                else giaVe[i] = 8000;             
            }

            int[] gheDaBan = { 2, 7, 9, 11 };

            for (int i = 0; i < 15; i++)
            {
                Button btnGhe = new Button
                {
                    Text = (i + 1).ToString(),
                    Size = new Size(btnWidth, btnHeight),
                    Location = new Point(xStart + (i % cols) * (btnWidth + 10),
                                         yStart + (i / cols) * (btnHeight + 10)),
                    Font = new Font("Arial", 12),
                    Tag = giaVe[i]
                };
                if (Array.Exists(gheDaBan, g => g == i + 1))
                    btnGhe.BackColor = Color.Yellow;
                else
                    btnGhe.BackColor = Color.White;

                btnGhe.Click += (s, e) =>
                {
                    Button b = s as Button;
                    if (b.BackColor == Color.White)
                    {
                        b.BackColor = Color.Blue;
                    }
                    else if (b.BackColor == Color.Yellow)
                        MessageBox.Show($"Ghế {b.Text} đã bán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    CapNhatThanhTien();
                };


                this.Controls.Add(btnGhe);
            }
            
        }

    }
}

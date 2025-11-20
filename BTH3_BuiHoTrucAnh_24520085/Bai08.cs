using System;
using System.Drawing;
using System.Windows.Forms;

namespace BTH3_BuiHoTrucAnh_24520085
{
    public partial class Bai08 : Form
    {
        private Label lblQLTTTK, lblSTK, lblTenKH, lblDChiKH, lblBalance, lblTongTien;
        private TextBox txtSTK, txtTenKH, txtDChiKH, txtBalance, txtTongTien;
        private Button btnThem, btnXoa, btnThoat;
        private ListView lv;

        public Bai08()
        {
            InitializeComponent();

            this.Text = "Quản Lý Tài Khoản";
            this.Size = new Size(720, 650);

            lblQLTTTK = new Label
            {
                Font = new Font("Arial", 30),
                ForeColor = Color.Blue,
                Text = "QUẢN LÝ THÔNG TIN TÀI KHOẢN",
                Size = new Size(720, 50),
                Location = new Point(20, 10)
            };
            this.Controls.Add(lblQLTTTK);

            lblSTK = new Label
            {
                Text = "Số tài khoản",
                Size = new Size(175, 50),
                Font = new Font("Arial", 12),
                Location = new Point(50, 50),
                TextAlign = ContentAlignment.BottomRight
            };
            this.Controls.Add(lblSTK);

            lblTenKH = new Label
            {
                Text = "Tên khách hàng",
                Size = new Size(175, 50),
                Font = new Font("Arial", 12),
                Location = new Point(50, 75),
                TextAlign = ContentAlignment.BottomRight
            };
            this.Controls.Add(lblTenKH);

            lblDChiKH = new Label
            {
                Text = "Địa chỉ khách hàng",
                Size = new Size(175, 50),
                Font = new Font("Arial", 12),
                Location = new Point(50, 100),
                TextAlign = ContentAlignment.BottomRight
            };
            this.Controls.Add(lblDChiKH);

            lblBalance = new Label
            {
                Text = "Số tiền trong tài khoản",
                Size = new Size(175, 50),
                Font = new Font("Arial", 12),
                Location = new Point(50, 125),
                TextAlign = ContentAlignment.BottomRight
            };
            this.Controls.Add(lblBalance);

            txtSTK = new TextBox { Size = new Size(350, 50), Location = new Point(230, 80) };
            txtTenKH = new TextBox { Size = new Size(350, 50), Location = new Point(230, 105) };
            txtDChiKH = new TextBox { Size = new Size(350, 50), Location = new Point(230, 130) };
            txtBalance = new TextBox { Size = new Size(350, 50), Location = new Point(230, 155) };

            this.Controls.Add(txtSTK);
            this.Controls.Add(txtTenKH);
            this.Controls.Add(txtDChiKH);
            this.Controls.Add(txtBalance);

            btnThem = new Button
            {
                Text = "Thêm/Cập nhật",
                Font = new Font("Arial", 11),
                Size = new Size(125, 30),
                Location = new Point(270, 190),
                BackColor = Color.LightGray
            };
            btnThem.Click += BtnThem_Click;

            btnXoa = new Button
            {
                Text = "Xóa",
                Font = new Font("Arial", 11),
                Size = new Size(75, 30),
                Location = new Point(410, 190),
                BackColor = Color.LightGray
            };
            btnXoa.Click += BtnXoa_Click;

            btnThoat = new Button
            {
                Text = "Thoát",
                Font = new Font("Arial", 11),
                Size = new Size(80, 30),
                Location = new Point(500, 190),
                BackColor = Color.LightGray
            };
            btnThoat.Click += BtnThoat_Click;

            this.Controls.Add(btnThem);
            this.Controls.Add(btnXoa);
            this.Controls.Add(btnThoat);

            lblTongTien = new Label
            {
                Text = "Tổng tiền:",
                Font = new Font("Arial", 12),
                Size = new Size(80, 30),
                Location = new Point(335, 550)
            };
            this.Controls.Add(lblTongTien);

            txtTongTien = new TextBox
            {
                Size = new Size(250, 50),
                Location = new Point(425, 550)
            };
            this.Controls.Add(txtTongTien);

            // LISTVIEW -------------------------------
            lv = new ListView
            {
                Size = new Size(650, 300),
                Location = new Point(25, 225),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };

            lv.Columns.Add("Số tài khoản", 120);
            lv.Columns.Add("Tên khách hàng", 160);
            lv.Columns.Add("Địa chỉ", 200);
            lv.Columns.Add("Số tiền", 120);

            lv.Click += Lv_Click;

            this.Controls.Add(lv);
        }

        private bool KiemTraThongTin()
        {
            if (string.IsNullOrWhiteSpace(txtSTK.Text) ||
                string.IsNullOrWhiteSpace(txtTenKH.Text) ||
                string.IsNullOrWhiteSpace(txtDChiKH.Text) ||
                string.IsNullOrWhiteSpace(txtBalance.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return false;
            }


            long soTaiKhoan;
            if (!long.TryParse(txtSTK.Text, out soTaiKhoan) || soTaiKhoan <= 0)
            {
                MessageBox.Show("Số tài khoản phải là số nguyên dương!");
                return false;
            }

            long soTien;
            if (!long.TryParse(txtBalance.Text, out soTien))
            {
                MessageBox.Show("Số tiền phải là số!");
                return false;
            }

            return true;
        }


        private void TinhTongTien()
        {
            long tong = 0;

            foreach (ListViewItem item in lv.Items)
            {
                long n;
                if (long.TryParse(item.SubItems[3].Text, out n))
                    tong += n;
            }

            txtTongTien.Text = tong.ToString();
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraThongTin()) return;

            string stk = txtSTK.Text.Trim();
            ListViewItem itemTonTai = null;

            foreach (ListViewItem it in lv.Items)
            {
                if (it.SubItems[0].Text == stk)
                {
                    itemTonTai = it;
                    break;
                }
            }

            if (itemTonTai == null)
            {
                // Thêm mới
                ListViewItem item = new ListViewItem(stk);
                item.SubItems.Add(txtTenKH.Text);
                item.SubItems.Add(txtDChiKH.Text);
                item.SubItems.Add(txtBalance.Text);

                lv.Items.Add(item);

                MessageBox.Show("Thêm mới thành công!");
            }
            else
            {
                // Cập nhật
                itemTonTai.SubItems[1].Text = txtTenKH.Text;
                itemTonTai.SubItems[2].Text = txtDChiKH.Text;
                itemTonTai.SubItems[3].Text = txtBalance.Text;

                MessageBox.Show("Cập nhật thành công!");
            }

            TinhTongTien();
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string stk = txtSTK.Text.Trim();
            ListViewItem itemCanXoa = null;

            foreach (ListViewItem it in lv.Items)
            {
                if (it.SubItems[0].Text == stk)
                {
                    itemCanXoa = it;
                    break;
                }
            }

            if (itemCanXoa == null)
            {
                MessageBox.Show("Không tìm thấy số tài khoản cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                lv.Items.Remove(itemCanXoa);
                MessageBox.Show("Xóa thành công!");
                TinhTongTien();
            }
        }

        private void Lv_Click(object sender, EventArgs e)
        {
            if (lv.SelectedItems.Count == 0) return;

            ListViewItem r = lv.SelectedItems[0];

            txtSTK.Text = r.SubItems[0].Text;
            txtTenKH.Text = r.SubItems[1].Text;
            txtDChiKH.Text = r.SubItems[2].Text;
            txtBalance.Text = r.SubItems[3].Text;
        }

        private void BtnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

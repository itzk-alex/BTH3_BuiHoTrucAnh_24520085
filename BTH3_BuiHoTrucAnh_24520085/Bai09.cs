using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace BTH3_BuiHoTrucAnh_24520085
{
    public partial class Bai09 : Form
    {
        int currentRowIndex = -1; 

        public Bai09()
        {
            InitializeComponent();
            this.Text = "Nhập Liệu Sinh Viên";
            this.Size = new Size(720, 700);

            GroupBox group = new GroupBox
            {
                Text = "Thông Tin Sinh Viên",
                Size = new Size(650, 300),
                Location = new Point(30, 20)
            };
            this.Controls.Add(group);

            Label lblmssv = new Label { Text = "Mã Sinh Viên", Size = new Size(100, 30), Location = new Point(150, 20) };
            Label lblHoTen = new Label { Text = "Họ Tên", Size = new Size(100, 30), Location = new Point(150, 50) };
            Label lblCN = new Label { Text = "Chuyên Ngành", Size = new Size(100, 30), Location = new Point(150, 80) };
            Label lblGioiTinh = new Label { Text = "Giới Tính", Size = new Size(100, 30), Location = new Point(150, 115) };
            Label lblChon = new Label { Text = "Chọn Các Môn Học Tham Gia", Size = new Size(300, 30), Location = new Point(150, 155) };
            group.Controls.AddRange(new Control[] { lblmssv, lblHoTen, lblCN, lblGioiTinh, lblChon });

            TextBox tbmssv = new TextBox { Size = new Size(150, 25), Location = new Point(250, 20) };
            TextBox tbHoTen = new TextBox { Size = new Size(200, 25), Location = new Point(250, 50) };
            group.Controls.AddRange(new Control[] { tbmssv, tbHoTen });

            ComboBox cbCN = new ComboBox { Size = new Size(200, 25), Location = new Point(250, 80) };
            cbCN.Items.AddRange(new string[]
            {
                "Truyền Thông Đa Phương Tiện","Thương Mại Điện Tử","Khoa Học Dữ Liệu",
                "Khoa Học Máy Tính","Mạng máy tính và TTDL","Kỹ Thuật Phần Mềm",
                "Hệ Thống Thông Tin (CTTT)","Kỹ Thuật Máy Tính","Trí Tuệ Nhân Tạo",
                "Công Nghệ Thông Tin","Công Nghệ Thông Tin VN","An Toàn Thông Tin",
                "Thiết Kế Vi Mạch"
            });
            group.Controls.Add(cbCN);

            CheckBox cbNam = new CheckBox { Text = "Nam", Location = new Point(250, 115) };
            CheckBox cbNu = new CheckBox { Text = "Nữ", Location = new Point(400, 115) };
            group.Controls.AddRange(new Control[] { cbNam, cbNu });

            ListBox lb1 = new ListBox { Size = new Size(200, 75), Location = new Point(150, 185), SelectionMode = SelectionMode.MultiExtended };
            lb1.Items.AddRange(new string[] {
                "Nhập môn lập trình","Lập trình hướng đối tượng","Cấu trúc dữ liệu và giải thuật",
                "Cơ sở dữ liệu","Nhập môn Mạng máy tính","Kiến trúc máy tính",
                "Hệ điều hành","Lập trình trực quan","Tổ chức và cấu trúc máy tính",
                "Đại số tuyến tính","Cấu trúc rời rạc","Xác suất thống kê","Giải tích"
            });
            ListBox lb2 = new ListBox { Size = new Size(200, 75), Location = new Point(400, 185), SelectionMode = SelectionMode.MultiExtended };
            group.Controls.AddRange(new Control[] { lb1, lb2 });

            ToolTip tip = new ToolTip();
            tip.SetToolTip(lb1, "Giữ Ctrl hoặc Shift để chọn nhiều môn");
            tip.SetToolTip(lb2, "Giữ Ctrl hoặc Shift để chọn nhiều môn");

            Button btnRight = new Button { Text = ">", Size = new Size(35, 25), Location = new Point(357, 195) };
            Button btnLeft = new Button { Text = "<", Size = new Size(35, 25), Location = new Point(357, 220) };
            group.Controls.AddRange(new Control[] { btnRight, btnLeft });

            Button btnLuu = new Button { Text = "Lưu Thông Tin", Size = new Size(100, 25), Location = new Point(250, 265) };
            Button btnXoa = new Button { Text = "Xóa Chọn", Size = new Size(75, 25), Location = new Point(350, 265) };
            group.Controls.AddRange(new Control[] { btnLuu, btnXoa });

            Button btnSua = new Button { Text = "Sửa Thông Tin", Size = new Size(100, 25), Location = new Point(150, 265) };
            Button btnXoaBG = new Button { Text = "Xóa bản ghi", Size = new Size(100, 25), Location = new Point(425, 265) };
            group.Controls.AddRange(new Control[] { btnSua, btnXoaBG });

            DataGridView dgv = new DataGridView
            {
                Size = new Size(650, 250),
                Location = new Point(30, 350),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false
            };
            dgv.Columns.Add("MSSV", "MSSV");
            dgv.Columns.Add("HoTen", "Họ Tên");
            dgv.Columns.Add("ChuyenNganh", "Chuyên Ngành");
            dgv.Columns.Add("GioiTinh", "Giới Tính");
            dgv.Columns.Add("MonHoc", "Môn Học");
            dgv.Columns.Add("SoMon", "Số môn");
            this.Controls.Add(dgv);


            btnRight.Click += (s, e) =>
            {
                foreach (var item in lb1.SelectedItems)
                {
                    if (!lb2.Items.Contains(item))
                        lb2.Items.Add(item);
                }
            };
            btnLeft.Click += (s, e) =>
            {
                List<object> selected = lb2.SelectedItems.Cast<object>().ToList();
                foreach (var item in selected)
                    lb2.Items.Remove(item);
            };


            btnLuu.Click += (s, e) =>
            {
                string mssv = tbmssv.Text.Trim();
                string hoTen = tbHoTen.Text.Trim();
                string cn = cbCN.Text.Trim();
                bool namChecked = cbNam.Checked;
                bool nuChecked = cbNu.Checked;

                if (namChecked && nuChecked)
                {
                    MessageBox.Show("Chỉ chọn Nam hoặc Nữ");
                    return;
                }
                if (!namChecked && !nuChecked)
                {
                    MessageBox.Show("Vui lòng chọn giới tính");
                    return;
                }
                string gioiTinh = namChecked ? "Nam" : "Nữ";

                if (string.IsNullOrEmpty(mssv) || string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(cn) || lb2.Items.Count == 0)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin và chọn môn học");
                    return;
                }

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.Cells["MSSV"].Value != null && row.Cells["MSSV"].Value.ToString() == mssv)
                    {
                        MessageBox.Show("MSSV này đã xuất hiện, không thể thêm lại!");
                        return;
                    }
                }

                string monHoc = string.Join(", ", lb2.Items.Cast<string>());
                dgv.Rows.Add(mssv, hoTen, cn, gioiTinh, monHoc, lb2.Items.Count);
                MessageBox.Show("Lưu thông tin thành công!");
            };


            btnXoa.Click += (s, e) =>
            {
                tbmssv.Clear();
                tbHoTen.Clear();
                cbCN.SelectedIndex = -1;
                cbNam.Checked = false;
                cbNu.Checked = false;
                lb2.Items.Clear();
                currentRowIndex = -1;
            };


            btnXoaBG.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count > 0)
                {
                    DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa bản ghi này?", "Xác nhận", MessageBoxButtons.YesNo);
                    if (dr == DialogResult.Yes)
                        dgv.Rows.RemoveAt(dgv.SelectedRows[0].Index);
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn bản ghi cần xóa.");
                }
            };


            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    currentRowIndex = e.RowIndex;
                    DataGridViewRow row = dgv.Rows[currentRowIndex];

                    tbmssv.Text = row.Cells["MSSV"].Value.ToString();
                    tbHoTen.Text = row.Cells["HoTen"].Value.ToString();
                    cbCN.Text = row.Cells["ChuyenNganh"].Value.ToString();

                    string gioiTinh = row.Cells["GioiTinh"].Value.ToString();
                    cbNam.Checked = gioiTinh == "Nam";
                    cbNu.Checked = gioiTinh == "Nữ";

                    lb2.Items.Clear();
                    string[] monHoc = row.Cells["MonHoc"].Value.ToString().Split(new string[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
                    lb2.Items.AddRange(monHoc);
                }
            };

            btnSua.Click += (s, e) =>
            {
                if (currentRowIndex >= 0)
                {
                    string hoTen = tbHoTen.Text.Trim();
                    string cn = cbCN.Text.Trim();
                    bool namChecked = cbNam.Checked;
                    bool nuChecked = cbNu.Checked;

                    if (namChecked && nuChecked)
                    {
                        MessageBox.Show("Chỉ chọn Nam hoặc Nữ");
                        return;
                    }
                    if (!namChecked && !nuChecked)
                    {
                        MessageBox.Show("Vui lòng chọn giới tính");
                        return;
                    }

                    string gioiTinh = namChecked ? "Nam" : "Nữ";

                    if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(cn))
                    {
                        MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                        return;
                    }

                    dgv.Rows[currentRowIndex].Cells["HoTen"].Value = hoTen;
                    dgv.Rows[currentRowIndex].Cells["ChuyenNganh"].Value = cn;
                    dgv.Rows[currentRowIndex].Cells["GioiTinh"].Value = gioiTinh;

                    string monHoc = string.Join(", ", lb2.Items.Cast<string>());
                    dgv.Rows[currentRowIndex].Cells["MonHoc"].Value = monHoc;
                    dgv.Rows[currentRowIndex].Cells["SoMon"].Value = lb2.Items.Count;

                    MessageBox.Show("Cập nhật thông tin thành công!");
                    currentRowIndex = -1;
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn bản ghi cần sửa.");
                }
            };
        }
    }
}

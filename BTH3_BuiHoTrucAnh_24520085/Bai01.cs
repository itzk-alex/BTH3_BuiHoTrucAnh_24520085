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
    public partial class Bai01 : Form
    {
        public Bai01()
        {
            InitializeComponent();

            this.Load += Form1_Load;
            this.Shown += Form1_Shown;
            this.Activated += Form1_Activated;
            this.Deactivate += Form1_Deactivate;
            this.VisibleChanged += Form1_VisibleChanged;
            this.HandleCreated += Form1_HandleCreated;
            this.HandleDestroyed += Form1_HandleDestroyed;
            this.Resize += Form1_Resize;
            this.Paint += Form1_Paint;
            this.FormClosing += Form1_FormClosing;
            this.FormClosed += Form1_FormClosed;

        }

        private void Log(string msg)
        {
            string line = $"[{DateTime.Now:HH:mm:ss}] {msg}";
            lstLog.Items.Add(line);
            System.IO.File.AppendAllText("log.txt", line + Environment.NewLine);
        }

        private void Form1_HandleCreated (object sender, EventArgs e)
        {
            Log("HandleCreated - Form vừa tạo handle");
        }
        
        private void Form1_Load (object sender, EventArgs e)
        {
            Log("Load - Form chuẩn bị hiển thị");
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            Log("Shown - Form đã hiển thị");
        }

        private void Form1_Activated (object sender, EventArgs e)
        {
            Log("Activated - Form nhận focus");
        }
        private void Form1_Deactivate (object sender, EventArgs e)
        {
            Log("Deactivate - Form mất focus");
        }

        private void Form1_VisibleChanged (object sender, EventArgs e)
        {
            Log($"VisibleChanged - Visible = {this.Visible}");
        }

        private void Form1_Resize (object sender, EventArgs e)
        {
            Log($"Resize - WindowState = {this.WindowState}");
        }

        private void Form1_Paint (object sender, PaintEventArgs e)
        {
            Log("Paint - Form đã được vẽ lại (repaint)");
        }

        private void Form1_FormClosing (object sender, FormClosingEventArgs e)
        {
            Log($"Form Closing - Lý do: {e.CloseReason}");

            var r = MessageBox.Show ("Bạn có chắc chắc muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if ( r == DialogResult.No)
            {
                e.Cancel = true;
                this.Hide();
                Log("FormClosing - Người dùng hủy đóng");
            }
        }

        private void Form1_FormClosed (object sender, FormClosedEventArgs e)
        {
            Log("FormClosed - Form đã đóng hoàn toàn");
        }

        private void Form1_HandleDestroyed (object sender, EventArgs e)
        {
            Log("HandledDestroy - Handle của form bị hủy");
        }

        



    }
}

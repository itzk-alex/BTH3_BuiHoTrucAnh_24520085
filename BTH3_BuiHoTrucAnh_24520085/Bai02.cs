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
    public partial class Bai02 : Form
    {
        private Random rnd = new Random();
        public Bai02()
        {
            InitializeComponent();

            this.Text = "Demo Paint Event";
            this.Size = new Size(400, 300);
            this.BackColor = Color.White;

            this.Paint += Form2_Paint;

            Button btnRepaint = new Button
            {
                Text = "Repaint",
                Location = new Point(10, 10)
            };
            btnRepaint.Click += (s, e) => this.Invalidate();
            this.Controls.Add(btnRepaint);
        }

        private void Form2_Paint (object sender, PaintEventArgs e)
        {
            int x = rnd.Next(this.ClientSize.Width-100);
            int y = rnd.Next(this.ClientSize.Height - 30);

            e.Graphics.DrawString("Paint Event", new Font("Arial", 16), Brushes.Blue, x, y); 
        }
    }
}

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
    public partial class Bai03 : Form
    {
        public Bai03()
        {
            InitializeComponent();

            this.Text = "Change Color";
            this.Size = new Size(300, 300);
            Button ChangeColor = new Button
            {
                Text = "Change Color",
                Location = new Point(90, 90),
                Size = new Size (100,40)
            };

            ChangeColor.Click += (s, e) =>
            {
                Random rnd = new Random();
                this.BackColor = Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));
            };
            this.Controls.Add(ChangeColor);
        }
    }
}

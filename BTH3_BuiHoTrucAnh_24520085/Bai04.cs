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
    public partial class Bai04 : Form
    {
        private MenuStrip menuStrip;
        private ToolStripMenuItem formatMenu;
        private ToolStripMenuItem colorMenuItem;
        public Bai04()
        {
            InitializeComponent();
            this.Text = "Demo Menu + ColorDialog";
            this.Size = new Size(400, 300);

            menuStrip = new MenuStrip();

            formatMenu = new ToolStripMenuItem("Format");

            colorMenuItem = new ToolStripMenuItem("Color");

            colorMenuItem.Click += ColorMenuItem_Click;

            formatMenu.DropDownItems.Add(colorMenuItem);

            menuStrip.Items.Add(formatMenu);

            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

        }

        private int[] customColors = new int[16];

        private void ColorMenuItem_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.FullOpen = true;         
                colorDialog.Color = this.BackColor;   
                colorDialog.CustomColors = customColors; 

                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    this.BackColor = colorDialog.Color;
                    customColors = colorDialog.CustomColors; 
                }
            }
        }

    }
}

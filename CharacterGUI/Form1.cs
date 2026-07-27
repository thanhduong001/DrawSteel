using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;


namespace CharacterGUI
{
    public partial class Form1 : Form
    {

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]

        private static extern IntPtr CreateRoundRectRgn
            (
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nHeightEllipse
            );

        public Form1()
        {
            InitializeComponent();
            Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 25, 25));
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn_add_property_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void btn_resource_Click(object sender, EventArgs e)
        {
            btn_resource.BackColor = Color.FromKnownColor(KnownColor.SandyBrown);
        }

        private void btn_main_act_Click(object sender, EventArgs e)
        {
            btn_main_act.BackColor = Color.FromKnownColor(KnownColor.SandyBrown);
        }

        private void btn_mano_Click(object sender, EventArgs e)
        {
            btn_mano.BackColor = Color.FromKnownColor(KnownColor.SandyBrown);
        }

        private void btn_movement_Click(object sender, EventArgs e)
        {
            btn_movement.BackColor = Color.FromKnownColor(KnownColor.SandyBrown);
        }

        private void btn_skills_Click(object sender, EventArgs e)
        {
            btn_skills.BackColor = Color.FromKnownColor(KnownColor.SandyBrown);
        }

        private void btn_triggers_Click(object sender, EventArgs e)
        {
            btn_triggers.BackColor = Color.FromKnownColor(KnownColor.SandyBrown);
        }

        private void btn_inv_Click(object sender, EventArgs e)
        {
            btn_inv.BackColor = Color.FromKnownColor(KnownColor.SandyBrown);
        }

        private void btn_add_property_Click_1(object sender, EventArgs e)
        {
            btn_add_property.BackColor = Color.FromKnownColor(KnownColor.SandyBrown);
        }
        private void btn_settings_Click(object sender, EventArgs e)
        {
            btn_settings.BackColor = Color.FromKnownColor(KnownColor.SandyBrown);
        }

        //______________________
        //______________________
        private void btn_resource_Leave(object sender, EventArgs e)
        {
            btn_resource.BackColor = Color.FromKnownColor(KnownColor.BlanchedAlmond);
        }

        private void btn_main_act_Leave(object sender, EventArgs e)
        {
            btn_main_act.BackColor = Color.FromKnownColor(KnownColor.BlanchedAlmond);
        }

        private void btn_mano_Leave(object sender, EventArgs e)
        {
            btn_mano.BackColor = Color.FromKnownColor(KnownColor.BlanchedAlmond);
        }

        private void btn_movement_Leave(object sender, EventArgs e)
        {
            btn_movement.BackColor = Color.FromKnownColor(KnownColor.BlanchedAlmond);
        }

        private void btn_skills_Leave(object sender, EventArgs e)
        {
            btn_skills.BackColor = Color.FromKnownColor(KnownColor.BlanchedAlmond);
        }

        private void btn_triggers_Leave(object sender, EventArgs e)
        {
            btn_triggers.BackColor = Color.FromKnownColor(KnownColor.BlanchedAlmond);
        }

        private void btn_inv_Leave(object sender, EventArgs e)
        {
            btn_inv.BackColor = Color.FromKnownColor(KnownColor.BlanchedAlmond);
        }

        private void btn_add_property_Leave(object sender, EventArgs e)
        {
            btn_add_property.BackColor = Color.FromKnownColor(KnownColor.BlanchedAlmond);
        }

        private void btn_settings_Leave(object sender, EventArgs e)
        {
            btn_settings.BackColor = Color.FromKnownColor(KnownColor.BlanchedAlmond);
        }
    }
}

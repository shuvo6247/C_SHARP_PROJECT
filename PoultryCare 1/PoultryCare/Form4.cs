using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace PoultryCare
{
    public partial class Form4 : Form
    {

        private int _currentUserId;
        private String _farmName;
        bool sidebarExpand=false;
        public Form4(int userId,string farmName)
        {
            InitializeComponent();
           _currentUserId=userId;
            _farmName=farmName;
            lblFarmDisplayName.Text = farmName;
           

         
            // Sidebar-er upore thaka label-e Farm Name set korche
            lblFarmDisplayName.Text = farmName;
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {
            sidebarTimer.Start();
        }

        private void sidebarTimer_Tick(object sender, EventArgs e)
        {
            if (sidebarExpand)
            {
                //if sidebar expand minimize
                sidebar.Width -= 7; 
                if(sidebar.Width <= sidebar.MinimumSize.Width){
                    sidebar.Width = sidebar.MinimumSize.Width;
                    sidebarExpand = false;
                    sidebarTimer.Stop();
                }
            }
            else
            {
                sidebar.Width += 7;
                if(sidebar.Width >= sidebar.MaximumSize.Width)
                {
                    sidebar.Width = sidebar.MaximumSize.Width;
                    sidebarExpand= true;
                    sidebarTimer.Stop();
                }
            }
        }
        bool production = false;
                
        private void ProductionTransition_Tick(object sender, EventArgs e)
        {
            if (production == false)
            {
                flowLayoutPanel1.Height += 10;
                if (flowLayoutPanel1.Height >= 159)
                {
                    ProductionTransition.Stop();
                    production = true;
                }
            }
            else
            {
                flowLayoutPanel1.Height -= 10;
                if(flowLayoutPanel1.Height <= 33)
                {
                    ProductionTransition.Stop();
                    production = false;
                }
            }
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            ProductionTransition.Start();
        }

        private void guna2Button13_Click(object sender, EventArgs e)
        {

        }

        private void userControl21_Load(object sender, EventArgs e)
        {
            userControl11 .Hide();
            userControl21 .Hide();
        }

        private void guna2Button10_Click(object sender, EventArgs e)
        {
            UserControl1 uc = new UserControl1(_currentUserId);
            mainContentPanel.Controls.Clear();
            mainContentPanel.Dock = DockStyle.Fill;
            mainContentPanel .BringToFront();
            mainContentPanel.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            //uc.Dock= DockStyle.Fill;
            //guna2Panel20.Controls.Add(uc);

        }

        private void guna2Button11_Click(object sender, EventArgs e)
        {
            mainContentPanel .Controls.Clear();
            mainContentPanel.Controls.Add(userControl21 );
           //userControl11 .Hide();
            userControl21 .Show();
            userControl21.BringToFront();
        }

        private void userControl11_Load(object sender, EventArgs e)
        {

        }

        private void mainContentPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

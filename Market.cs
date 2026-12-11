using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperMarketManagement
{
    public partial class Market : Form
    {
        public Market()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            Products pt = new Products();
            pt.Show();
        }

        private void Market_Load(object sender, EventArgs e)
        {

        }

        private void Button3_Click(object sender, EventArgs e)
        {
            Customer cr = new Customer();
            cr.Show();
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            Order cr = new Order();
            cr.Show();
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            Inventory iy = new Inventory();
            iy.Show();
        }

        private void Button5_Click(object sender, EventArgs e)
        {
            Dashboard dd = new Dashboard();
            dd.Show();
        }
    }
}

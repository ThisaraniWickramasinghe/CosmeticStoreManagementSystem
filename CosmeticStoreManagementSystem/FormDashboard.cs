using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CosmeticStoreManagementSystem
{
    public partial class FormDashboard : Form
    {
        //Class-level variables for forms
        private FormProduct pro;
        private FormOrders ord;
        private FormReportProducts reppro;
        private FormReportPayments reppay;

        public FormDashboard()
        {
            InitializeComponent();
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void productsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Check if the form is already open
            if (pro == null || pro.IsDisposed)
            {
                pro = new FormProduct();
                pro.MdiParent = this; // Set as child of the dashboard
                pro.WindowState = FormWindowState.Maximized;
                pro.Show();
            }
            else
            {
                pro.Focus(); // Bring the form to the front
            }
        }

        private void ordersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Check if the form is already open
            if (ord == null || ord.IsDisposed)
            {
                ord = new FormOrders();
                ord.MdiParent = this; // Set as child of the dashboard
                ord.WindowState = FormWindowState.Maximized;
                ord.Show();
            }
            else
            {
                ord.Focus(); // Bring the form to the front
            }
        }

        private void productReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Check if the product form is already open
            if (pro == null || pro.IsDisposed)
            {
                pro = new FormProduct(); // Create the product form
                pro.MdiParent = this; // Set as child of the dashboard
                pro.WindowState = FormWindowState.Maximized; // Maximize the window
                pro.Show(); // Show the product form
            }
            else
            {
                pro.Focus(); // Bring the form to the front if it's already open
            }

            // Check if the product report form (reppro) is already open
            if (reppro == null || reppro.IsDisposed)
            {
                reppro = new FormReportProducts(); // Create the product report form
                reppro.MdiParent = this; // Set as child of the dashboard
                reppro.WindowState = FormWindowState.Maximized; // Maximize the window
                reppro.Show(); // Show the product report form
            }
            else
            {
                reppro.Focus(); // Bring the form to the front if it's already open
            }
        }

        private void salesReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Check if the product form (pro) is already open
            if (pro == null || pro.IsDisposed)
            {
                pro = new FormProduct(); // Create the product form
                pro.MdiParent = this; // Set as child of the dashboard
                pro.WindowState = FormWindowState.Maximized; // Maximize the window
                pro.Show(); // Show the product form
            }
            else
            {
                pro.Focus(); // Bring the form to the front if it's already open
            }

            // Check if the payment report form (reppay) is already open
            if (reppay == null || reppay.IsDisposed)
            {
                reppay = new FormReportPayments(); // Create the payment report form
                reppay.MdiParent = this; // Set as child of the dashboard
                reppay.WindowState = FormWindowState.Maximized; // Maximize the window
                reppay.Show(); // Show the payment report form
            }
            else
            {
                reppay.Focus(); // Bring the payment report form to the front if it's already open
            }
        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {

        }
    }
}

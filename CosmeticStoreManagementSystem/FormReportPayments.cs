using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace CosmeticStoreManagementSystem
{
    public partial class FormReportPayments : Form
    {
        public FormReportPayments()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // Connection string to the database
                string connectionString = @"Data Source=DESKTOP-L7LM5B3;Initial Catalog=CosmeticStoreDB;Integrated Security=True";

                // Create SQL connection
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    // Open the connection
                    con.Open();

                    // Fetch all data from the required table
                    string sql = "SELECT * FROM tblPayments"; 
                    SqlDataAdapter dap = new SqlDataAdapter(sql, con);

                    // Fill data into a dataset
                    DataSet ds = new DataSet();
                    dap.Fill(ds);

                    // Create an instance of ReportDocument
                    CrystalReportPayments reportDocument = new CrystalReportPayments();

                    // Load the Crystal Report file
                    reportDocument.Load(@"C:\Users\Sachini Liyanage\source\repos\CosmeticStoreManagementSystem\CosmeticStoreManagementSystem\CrystalReportPayments.rpt");

                    // Set the data source for the report (using the dataset filled with the data)
                    reportDocument.SetDataSource(ds.Tables[0]);

                    // Set the report source for the CrystalReportViewer
                    crystalReportViewer1.ReportSource = reportDocument;

                    // Optionally, refresh the report viewer to update the display
                    crystalReportViewer1.Refresh();
                }
            }
            catch (Exception ex)
            {
                // Handle errors gracefully
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

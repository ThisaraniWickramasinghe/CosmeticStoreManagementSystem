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
    public partial class FormReportProducts : Form
    {
        public FormReportProducts()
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

                    // Fetch all data from the required table, adjust the query as per your requirements
                    string sql = "SELECT * FROM tblProducts"; // Modify table name as needed
                    SqlDataAdapter dap = new SqlDataAdapter(sql, con);

                    // Fill data into a dataset
                    DataSet ds = new DataSet();
                    dap.Fill(ds);

                    // Create an instance of ReportDocument
                    CrystalReportProducts reportDocument = new CrystalReportProducts();

                    // Load the Crystal Report file
                    reportDocument.Load(@"C: \Users\Sachini Liyanage\source\repos\CosmeticStoreManagementSystem\CosmeticStoreManagementSystem\CrystalReportProducts.rpt");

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

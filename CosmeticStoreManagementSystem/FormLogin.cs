using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace CosmeticStoreManagementSystem
{
    public partial class FormLogin : Form
    {
        // Connection string to connect to the database
        string connection = @"Data Source= DESKTOP-L7LM5B3; Initial Catalog= CosmeticStoreDB; Integrated Security=True";

        public FormLogin()
        {
            InitializeComponent();

        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Read username and password entered by the user
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            // Sql query to select data
            string query = "SELECT * FROM tblUsers WHERE Username = @Username AND Password = @Password ";

            // Connect to the database
            using (SqlConnection sqlConnection = new SqlConnection(connection))
            {
                try
                {
                    // Open the connection
                    sqlConnection.Open();

                    // Prepare the SQL command
                    using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                    {
                        // Add parameters to avoid SQL injection
                        sqlCommand.Parameters.AddWithValue("@Username", username);
                        sqlCommand.Parameters.AddWithValue("@Password", password);

                        // Execute the query
                        SqlDataReader reader = sqlCommand.ExecuteReader();

                        if (reader.HasRows)
                        {
                            // Login successful
                            MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            // Direct to dashboard
                            this.Hide(); 
                            FormDashboard dashboard = new FormDashboard();
                            dashboard.Show();
                        }
                        else
                        {
                            // Invalid credentials
                            MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle any errors
                    MessageBox.Show($"Error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            //Close this application
            this.Close();
        }
    }
}

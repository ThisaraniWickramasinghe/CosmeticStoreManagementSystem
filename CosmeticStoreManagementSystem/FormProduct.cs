using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CosmeticStoreManagementSystem
{
    public partial class FormProduct : Form
    {
        // Connection string to the database
        string connectionString = @"Data Source=DESKTOP-L7LM5B3;Initial Catalog=CosmeticStoreDB;Integrated Security=True";

        public FormProduct()
        {
            InitializeComponent();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if the ProductID field is empty
                if (string.IsNullOrWhiteSpace(txtProductID.Text))
                {
                    MessageBox.Show("Please select a product to update.");
                    return;
                }

                // Check if Name, Brand, and Category fields are empty
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Please enter a valid name.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtBrand.Text))
                {
                    MessageBox.Show("Please enter a valid brand.");
                    return;
                }

                if (cmbCategory.SelectedIndex == -1) // Ensure a valid category is selected
                {
                    MessageBox.Show("Please select a valid category.");
                    return;
                }

                // Validate Price field
                if (!decimal.TryParse(txtPrice.Text, out decimal price))
                {
                    MessageBox.Show("Please enter a valid price.");
                    return;
                }

                // Validate Quantity field
                if (!int.TryParse(txtQuantity.Text, out int quantity))
                {
                    MessageBox.Show("Please enter a valid quantity.");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // SQL query to update product details based on the ProductID
                    string query = "UPDATE tblProducts SET Name = @Name, Brand = @Brand, Category = @Category, Price = @Price, Quantity = @Quantity, ExpiryDate = @ExpiryDate WHERE ProductID = @ProductID";

                    // Create a SQL command with the query and connection
                    SqlCommand cmd = new SqlCommand(query, conn);

                    // Pass values from the input fields to the SQL query
                    cmd.Parameters.AddWithValue("@ProductID", txtProductID.Text);
                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@Brand", txtBrand.Text);
                    cmd.Parameters.AddWithValue("@Category", cmbCategory.SelectedItem?.ToString());
                    cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(txtPrice.Text));
                    cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(txtQuantity.Text));
                    cmd.Parameters.AddWithValue("@ExpiryDate", dtpEXP.Value);

                    conn.Open(); // Open the database connection
                    cmd.ExecuteNonQuery(); // Execute the SQL query
                    MessageBox.Show("Product updated successfully!");
                    ClearFields(); // Clear input fields
                    LoadProducts(); // Refresh the DataGridView to show updated data
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Input data format error: " + ex.Message);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message);
            }

        }

     

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Check if required fields are empty
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPrice.Text) || string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Please fill out all required fields."); // Show error if fields are empty
                return; // Stop execution if validation fails
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open(); // Open database connection

                    // SQL query to get the last ProductID
                    string getLastIdQuery = "SELECT TOP 1 ProductID FROM tblProducts ORDER BY ProductID DESC";
                    SqlCommand getLastIdCmd = new SqlCommand(getLastIdQuery, conn);
                    object lastIdObj = getLastIdCmd.ExecuteScalar(); // Execute query and get the result

                    string newProductId; // Variable to store the new ProductID

                    if (lastIdObj != null) // Check if there is an existing ProductID
                    {
                        string lastId = lastIdObj.ToString(); // Get the last ProductID (e.g., "P003")
                        int numericPart = int.Parse(lastId.Substring(1)); // Extract the numeric part (e.g., 003)
                        newProductId = "P" + (numericPart + 1).ToString("D3"); // Increment and format to next ID (e.g., "P004")
                    }
                    else
                    {
                        newProductId = "P001"; // Start with "P001" if no records exist
                    }

                    // SQL query to insert new product
                    string insertQuery = "INSERT INTO tblProducts (ProductID, Name, Brand, Category, Price, Quantity, ExpiryDate) " +
                                         "VALUES (@ProductID, @Name, @Brand, @Category, @Price, @Quantity, @ExpiryDate)";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);

                    // Setting parameter values for the SQL query
                    insertCmd.Parameters.AddWithValue("@ProductID", newProductId); // Set the new ProductID
                    insertCmd.Parameters.AddWithValue("@Name", txtName.Text); // Set the product name
                    insertCmd.Parameters.AddWithValue("@Brand", txtBrand.Text); // Set the product brand
                    insertCmd.Parameters.AddWithValue("@Category", cmbCategory.SelectedItem?.ToString()); // Set the category
                    insertCmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(txtPrice.Text)); // Set the price
                    insertCmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(txtQuantity.Text)); // Set the quantity
                    insertCmd.Parameters.AddWithValue("@ExpiryDate", dtpEXP.Value); // Set the expiry date

                    insertCmd.ExecuteNonQuery(); // Execute the insert query
                    MessageBox.Show("Product added successfully!"); // Show success message

                    ClearFields(); // Clear the input fields after adding
                    LoadProducts(); // Refresh the DataGridView to show the new product
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message); // Display error if something goes wrong
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // Ensure the ProductID is not empty or invalid
                if (string.IsNullOrWhiteSpace(txtProductID.Text))
                {
                    MessageBox.Show("Please select a product to delete.");
                    return;
                }

                // Confirm deletion action
                DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this product?", "Confirm Deletion", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.No)
                {
                    return; // If No is clicked, exit the method without performing deletion
                }
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // SQL query to delete a product
                    string query = "DELETE FROM tblProducts WHERE ProductID = @ProductID";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@ProductID", txtProductID.Text);

                    conn.Open(); 
                    int rowsAffected = cmd.ExecuteNonQuery(); 

                    // Check if any rows were affected 
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Product deleted successfully!");
                        ClearFields(); 
                        LoadProducts(); 
                    }
                    else
                    {
                        MessageBox.Show("Product not found or already deleted.");
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtProductID.Clear(); // Clear ProductID textbox
            txtName.Clear(); // Clear Name textbox
            txtBrand.Clear(); // Clear Brand textbox
            cmbCategory.SelectedIndex = -1; // Reset Category dropdown
            txtPrice.Clear(); // Clear Price textbox
            txtQuantity.Clear(); // Clear Quantity textbox
            dtpEXP.Value = DateTime.Now; // Reset ExpiryDate picker
        }

        private void FormProduct_Load(object sender, EventArgs e)
        {
            LoadProducts();
            LoadProductNames();
            PopulateCategoryComboBox();
        }

        private void LoadProducts()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM tblProducts"; // Query to fetch all products
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table); // Fill DataTable with query results
                dgvProducts.DataSource = table; // Set DataGridView data source
            }
        }

        private void LoadProductNames()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    // SQL query to get all product names
                    string query = "SELECT DISTINCT Name FROM tblProducts";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    conn.Open(); // Open the database connection

                    SqlDataReader reader = cmd.ExecuteReader(); // Execute query and get data
                    cmbName.Items.Clear(); // Clear existing items in the combo box

                    while (reader.Read())
                    {
                        cmbName.Items.Add(reader["Name"].ToString()); // Add each product name to the combo box
                    }

                    reader.Close(); // Close the reader
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading product names: " + ex.Message); // Show error if something goes wrong
                }
            }
        }

        private void PopulateCategoryComboBox()
        {
            // Clear existing items if any
            cmbCategory.Items.Clear();

            // Add categories to ComboBox
            cmbCategory.Items.Add("");
            cmbCategory.Items.Add("Skincare");
            cmbCategory.Items.Add("Makeup");
            cmbCategory.Items.Add("Nail");
            cmbCategory.Items.Add("Hair Care");

            // Optionally, set a default value
            cmbCategory.SelectedIndex = 0; // Select the first item by default
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Query to search products with similar names
                string query = "SELECT * FROM tblProducts WHERE Name LIKE @Name";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@Name", $"%{txtName.Text}%"); // Add search parameter
                DataTable table = new DataTable();
                adapter.Fill(table); // Fill DataTable with search results
                dgvProducts.DataSource = table; // Display search results in DataGridView
            }
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            LoadProducts(); // Reload all products
            txtName.Clear(); // Clear search bar
            cmbCategory.SelectedIndex = -1; // Reset dropdown
        }

        private void cmbName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbName.SelectedIndex != -1) // Check if a valid selection is made
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        // Query to filter products by the selected name
                        string query = "SELECT * FROM tblProducts WHERE Name = @Name";
                        SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                        adapter.SelectCommand.Parameters.AddWithValue("@Name", cmbName.SelectedItem.ToString());

                        DataTable table = new DataTable();
                        adapter.Fill(table); // Fill the DataTable with results
                        dgvProducts.DataSource = table; // Update DataGridView to show filtered products
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error filtering products: " + ex.Message); // Show error if something goes wrong
                    }
                }
            }
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0) // Ensure a row is selected
            {
                DataGridViewRow row = dgvProducts.SelectedRows[0];

                // Populate input fields with the selected product's data
                txtProductID.Text = row.Cells["ProductID"].Value.ToString(); // Set ProductID
                txtName.Text = row.Cells["Name"].Value.ToString(); // Set Name
                txtBrand.Text = row.Cells["Brand"].Value.ToString(); // Set Brand

                // Set the selected item in the ComboBox for Category
                string category = row.Cells["Category"].Value.ToString(); // Get Category from row
                if (cmbCategory.Items.Contains(category)) // Check if Category exists in ComboBox
                {
                    cmbCategory.SelectedItem = category; // Select matching item in ComboBox
                }
                else
                {
                    cmbCategory.SelectedIndex = -1; // Reset ComboBox if no match is found
                }

                txtPrice.Text = row.Cells["Price"].Value.ToString(); // Set Price
                txtQuantity.Text = row.Cells["Quantity"].Value.ToString(); // Set Quantity
                dtpEXP.Value = Convert.ToDateTime(row.Cells["ExpiryDate"].Value); // Set ExpiryDate
            }

        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvProducts.SelectedRows[0];

                txtProductID.Text = row.Cells["ProductID"].Value.ToString();
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtBrand.Text = row.Cells["Brand"].Value.ToString();

                // Category handling with case-insensitive matching and trimming
                string category = row.Cells["Category"]?.Value?.ToString()?.Trim() ?? "";
                if (!string.IsNullOrEmpty(category))
                {
                    cmbCategory.SelectedItem = cmbCategory.Items.Cast<string>()
                        .FirstOrDefault(item => string.Equals(item, category, StringComparison.OrdinalIgnoreCase));
                }
                else
                {
                    cmbCategory.SelectedIndex = -1; // Clear selection if no category
                }

                // Optional: Show a warning if category is not found
                if (cmbCategory.SelectedItem == null && !string.IsNullOrEmpty(category))
                {
                    MessageBox.Show($"Category '{category}' not found in the list. Please update the category options.",
                                    "Category Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                txtPrice.Text = row.Cells["Price"].Value.ToString();
                txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                dtpEXP.Value = Convert.ToDateTime(row.Cells["ExpiryDate"].Value);
            }
        }


        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

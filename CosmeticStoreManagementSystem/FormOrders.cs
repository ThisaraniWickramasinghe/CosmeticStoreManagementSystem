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
    public partial class FormOrders : Form
    {
        // Connection string to the database
        string connectionString = @"Data Source=DESKTOP-L7LM5B3;Initial Catalog=CosmeticStoreDB;Integrated Security=True";
        string currentOrderID; // Holds the current Order ID

        public FormOrders()
        {
            InitializeComponent();
            GenerateOrderID();
            PopulateProductComboBox();
            dtpDate.Value = DateTime.Now; // Set the DateTimePicker's value to the current date
        }

        private void GenerateOrderID()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(CAST(SUBSTRING(OrderID, 4, LEN(OrderID)) AS INT)), 0) + 1 FROM tblOrders", con);
                int nextID = Convert.ToInt32(cmd.ExecuteScalar());
                currentOrderID = $"ORD{nextID:000}"; // ID Format
                txtOrderID.Text = currentOrderID;
            }
        }



        private void FormOrders_Load(object sender, EventArgs e)
        {
            LoadOrderDetailsGrid();
        }

        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            //Save the order header into tblOrders
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "INSERT INTO tblOrders (OrderID, OrderDate, CustomerName, TotalAmount) VALUES (@OrderID, @OrderDate, @CustomerName, 0.00)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@OrderID", currentOrderID); 
                cmd.Parameters.AddWithValue("@OrderDate", dtpDate.Value); 
                cmd.Parameters.AddWithValue("@CustomerName", txtCustomerName.Text); 
                cmd.ExecuteNonQuery();
            }

            //Save product details into tblOrderDetails
            if (decimal.TryParse(txtPrice.Text, out decimal price) && int.TryParse(nudQuantity.Value.ToString(), out int quantity))
            {
                decimal productTotal = price * quantity; 

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string detailsQuery = "INSERT INTO tblOrderDetails (OrderID, ProductID, Price, Quantity, Total) VALUES (@OrderID, @ProductID, @Price, @Quantity, @Total)";
                    SqlCommand detailsCmd = new SqlCommand(detailsQuery, con);
                    detailsCmd.Parameters.AddWithValue("@OrderID", currentOrderID);
                    detailsCmd.Parameters.AddWithValue("@ProductID", cmbProductID.SelectedValue); 
                    detailsCmd.Parameters.AddWithValue("@Price", price); 
                    detailsCmd.Parameters.AddWithValue("@Quantity", quantity); 
                    detailsCmd.Parameters.AddWithValue("@Total", productTotal); 
                    detailsCmd.ExecuteNonQuery(); 
                }

                //Update the total amount in tblOrders based on the product total
                UpdateOrderTotal(); // Recalculate and update the total amount for the order
                LoadOrderDetailsGrid();

                MessageBox.Show("Order and product added successfully!");
            }

        }

        private void UpdateOrderTotal()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "UPDATE tblOrders SET TotalAmount = (SELECT SUM(Total) FROM tblOrderDetails WHERE OrderID = @OrderID) WHERE OrderID = @OrderID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@OrderID", currentOrderID);
                cmd.ExecuteNonQuery();
            }
        }

        private void LoadOrderDetailsGrid()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Modified query to retrieve all orders and their details
                string query = @"
                    SELECT 
                        o.OrderID, 
                        o.OrderDate, 
                        o.CustomerName, 
                        od.ProductID, 
                        od.Quantity, 
                        od.Price, 
                        (od.Quantity * od.Price) AS TotalAmount
                    FROM tblOrders o
                    INNER JOIN tblOrderDetails od ON o.OrderID = od.OrderID"; 

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt); // Fill the data table with the order details
                dgvOrders.DataSource = dt; // Display the data in the grid view
            }
        }




        private void btnCal_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtPrice.Text, out decimal price) && int.TryParse(nudQuantity.Value.ToString(), out int quantity))
            {
                decimal productTotal = price * quantity; 
                txtTotalAmount.Text = productTotal.ToString("F2"); // Display the total in the textbox

                // Enable Add Order button after calculating product total
                btnAddOrder.Enabled = true;
            }
            else
            {
                MessageBox.Show("Invalid price or quantity."); 
            }
        }

        private void linkLabelPayments_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (dgvOrders.SelectedRows.Count > 0)
            {
                // Get the OrderID and TotalAmount from the selected row
                string selectedOrderID = dgvOrders.SelectedRows[0].Cells["OrderID"].Value.ToString();
                decimal totalAmount = Convert.ToDecimal(dgvOrders.SelectedRows[0].Cells["TotalAmount"].Value);

                FormPayments paymentForm = new FormPayments(selectedOrderID, totalAmount);
                paymentForm.MdiParent = this.MdiParent;
                paymentForm.Show();
            }
            else
            {
                MessageBox.Show("Please select an order first.");
            }
        }

        private void cmbProductID_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedProductID = cmbProductID.SelectedValue?.ToString();
            if (!string.IsNullOrEmpty(selectedProductID))
            {
                FetchProductPrice(selectedProductID);
            }
        }

        private void FetchProductPrice(string productID)
        {
            if (string.IsNullOrEmpty(productID))
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT Price FROM tblProducts WHERE ProductID = @ProductID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ProductID", productID);

                var result = cmd.ExecuteScalar();
                if (result != null)
                {
                    txtPrice.Text = result.ToString();  // Display the price in the textbox
                }
                else
                {
                    txtPrice.Text = "0.00";  // Reset the price if product not found
                }
            }
        }



            private void PopulateProductComboBox()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT ProductID FROM tblProducts";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbProductID.DataSource = dt;
                    cmbProductID.ValueMember = "ProductID";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while fetching products: " + ex.Message);
                }
            }
        }




        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadOrderDetailsGrid();
        }

        private void FormOrders_Shown(object sender, EventArgs e)
        {
            
        }
    }
}

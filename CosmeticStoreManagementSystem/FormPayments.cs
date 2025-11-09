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
using System.Drawing.Printing;


namespace CosmeticStoreManagementSystem
{
    public partial class FormPayments : Form
    {
        // Connection string to the database
        string connectionString = @"Data Source=DESKTOP-L7LM5B3;Initial Catalog=CosmeticStoreDB;Integrated Security=True";

        private string orderID; 
        private decimal totalAmount;
        private decimal balance;

        public FormPayments(string orderID, decimal totalAmount)
        {
            InitializeComponent();
            this.orderID = orderID;  
            this.totalAmount = totalAmount;
            this.balance = totalAmount; // Initial balance is same as total amount
        }
        
        private void FormPayments_Load(object sender, EventArgs e)
        {
            GeneratePaymentID();
            txtTotalAmount.Text = $"LKR {totalAmount:N2}";
            txtOrderID.Text = orderID;
        }
        private void GeneratePaymentID()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(CAST(SUBSTRING(PaymentID, 4, LEN(PaymentID)) AS INT)), 0) + 1 FROM tblPayments", con);
                int nextID = Convert.ToInt32(cmd.ExecuteScalar());
                string paymentID = $"PAY{nextID:000}"; // ID Format
                txtPaymentID.Text = paymentID; // Display generated Payment ID
            }
        }

        private void txtAmountPaid_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtAmountPaid.Text, out decimal amountPaid))
            {
                balance = totalAmount - amountPaid;
                txtBalance.Text = $"LKR {balance:N2}"; 
            }
            else
            {
                txtBalance.Text = $"LKR {totalAmount:N2}"; // Default balance 
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            decimal amountPaid = Convert.ToDecimal(txtAmountPaid.Text);

            // Save the payment details in the database
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
                    INSERT INTO tblPayments (PaymentID, OrderID, TotalBill, AmountPaid, Balance)
                    VALUES (@PaymentID, @OrderID, @TotalAmount, @AmountPaid, @Balance)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@PaymentID", txtPaymentID.Text);
                cmd.Parameters.AddWithValue("@OrderID", orderID);
                cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                cmd.Parameters.AddWithValue("@AmountPaid", amountPaid);
                cmd.Parameters.AddWithValue("@Balance", balance);

                cmd.ExecuteNonQuery();
            }

            // Show print preview after saving payment
            ShowPrintPreview();
        }

        private void ShowPrintPreview()
        {
            PrintPreviewDialog previewDialog = new PrintPreviewDialog();
            PrintDocument printDoc = new PrintDocument();
            printDoc.PrintPage += new PrintPageEventHandler(PrintDoc_PrintPage);
            previewDialog.Document = printDoc;

            // Open the print preview maximized
            ((Form)previewDialog).WindowState = FormWindowState.Maximized;
            previewDialog.ShowDialog();
        }

        // Event to handle printing the bill
        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            // Define fonts and brushes with larger font sizes for better readability
            Font headerFont = new Font("Arial", 18, FontStyle.Bold); // Larger header
            Font subHeaderFont = new Font("Arial", 14, FontStyle.Bold); // Larger sub-header
            Font bodyFont = new Font("Arial", 12); // Larger body font
            Font footerFont = new Font("Arial", 10, FontStyle.Italic); // Footer font

            Brush headerBrush = Brushes.DarkBlue;
            Brush bodyBrush = Brushes.Black;
            Brush footerBrush = Brushes.Gray;

            Pen linePen = new Pen(Color.DarkGray, 1);
            Pen dottedLinePen = new Pen(Color.Gray, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot };

            // Define layout
            int leftMargin = e.MarginBounds.Left + 20;
            int topMargin = e.MarginBounds.Top + 20;
            int rightMargin = e.MarginBounds.Right - 20;
            int pageWidth = e.MarginBounds.Width;

            float yPos = topMargin;

            // Draw header: Store name and receipt title with larger fonts and centered
            g.DrawString("Cosmetic Store Management System", headerFont, headerBrush, (pageWidth / 2), yPos, new StringFormat { Alignment = StringAlignment.Center });
            yPos += headerFont.GetHeight(g) + 10;

            g.DrawString("Customer Payment Receipt", subHeaderFont, headerBrush, (pageWidth / 2), yPos, new StringFormat { Alignment = StringAlignment.Center });
            yPos += subHeaderFont.GetHeight(g) + 10;

            // Draw a thin line to separate the header from the content
            g.DrawLine(linePen, leftMargin, yPos, rightMargin, yPos);
            yPos += 15;

            // Draw order details: Order ID, Payment ID, Total Amount with reduced spacing
            g.DrawString($"Order ID: {orderID}", bodyFont, bodyBrush, leftMargin, yPos);
            yPos += bodyFont.GetHeight(g) + 5;

            g.DrawString($"Payment ID: {txtPaymentID.Text}", bodyFont, bodyBrush, leftMargin, yPos);
            yPos += bodyFont.GetHeight(g) + 5;

            g.DrawString($"Total Amount: {txtTotalAmount.Text}", bodyFont, bodyBrush, leftMargin, yPos);
            yPos += bodyFont.GetHeight(g) + 5;

            g.DrawString($"Amount Paid: LKR {txtAmountPaid.Text}", bodyFont, bodyBrush, leftMargin, yPos);
            yPos += bodyFont.GetHeight(g) + 5;

            g.DrawString($"Balance: {txtBalance.Text}", bodyFont, bodyBrush, leftMargin, yPos);
            yPos += bodyFont.GetHeight(g) + 10;

            // Draw another thin line to separate payment details from the footer
            g.DrawLine(dottedLinePen, leftMargin, yPos, rightMargin, yPos);
            yPos += 10;

            // Draw footer: Thank you message with a larger font
            g.DrawString("Thank you for shopping with us!", footerFont, footerBrush, (pageWidth / 2), yPos, new StringFormat { Alignment = StringAlignment.Center });

            // Ensure the content fits on a single page
            e.HasMorePages = false;
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {
         
        }
    }
}

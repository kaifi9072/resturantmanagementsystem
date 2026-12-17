
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace resturantmanagementsystem1
{
    public partial class RestaurantForm : Form
    {
        DataTable orderItems = new DataTable();

        int lastOrderID = 0;
        decimal lastTotal = 0;

        public RestaurantForm()
        {
            InitializeComponent();

            orderItems.Columns.Add("MenuItemID", typeof(int));
            orderItems.Columns.Add("FoodName", typeof(string));
            orderItems.Columns.Add("Quantity", typeof(int));
            orderItems.Columns.Add("Price", typeof(decimal));
            orderItems.Columns.Add("Total", typeof(decimal));

            this.Load += RestaurantForm_Load;
        }

        private void RestaurantForm_Load(object sender, EventArgs e)
        {
            dgvOrders.DataSource = orderItems;
            txtPrice.ReadOnly = true;

            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    string query = "SELECT CustomerID, CustomerName FROM Customers";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    cmbCustomer.DataSource = null;
                    cmbCustomer.Items.Clear();

                    cmbCustomer.DisplayMember = "CustomerName";
                    cmbCustomer.ValueMember = "CustomerID";
                    cmbCustomer.DataSource = dt;

                    if (dt.Rows.Count > 0)
                    {
                        cmbCustomer.SelectedIndex = 0;
                    }
                    else
                    {
                        MessageBox.Show("No customers found. Add a customer first.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAddFood_Click(object sender, EventArgs e)
        {
            int quantity;

            if (txtFoodName.Text.Trim() == "" ||
                !int.TryParse(txtQuantity.Text, out quantity) ||
                quantity <= 0)
            {
                MessageBox.Show("Enter food name and valid quantity");
                return;
            }

            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    string query = @"SELECT MenuItemID, Price
                                     FROM MenuItems
                                     WHERE ItemName = @name
                                     AND IsAvailable = 1";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@name", txtFoodName.Text.Trim());

                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (!dr.Read())
                    {
                        MessageBox.Show("Food not found");
                        dr.Close();
                        return;
                    }

                    int itemID = Convert.ToInt32(dr["MenuItemID"]);
                    decimal price = Convert.ToDecimal(dr["Price"]);

                    dr.Close();

                    decimal total = price * quantity;

                    orderItems.Rows.Add(
                        itemID,
                        txtFoodName.Text.Trim(),
                        quantity,
                        price,
                        total
                    );

                    MessageBox.Show("Food Added Successfully!");

                    txtFoodName.Clear();
                    txtQuantity.Clear();
                    txtPrice.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedValue == null ||
                orderItems.Rows.Count == 0)
            {
                MessageBox.Show("Select customer and add food first");
                return;
            }

            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                SqlTransaction trans = null;

                try
                {
                    con.Open();
                    trans = con.BeginTransaction();

                    int customerID =
                        Convert.ToInt32(cmbCustomer.SelectedValue);

                    decimal total = 0;

                    foreach (DataRow row in orderItems.Rows)
                    {
                        total += Convert.ToDecimal(row["Total"]);
                    }

                    string query = @"INSERT INTO Orders
                    (CustomerID, OrderDate, OrderStatus)
                    VALUES (@customer, GETDATE(), 'Pending');

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    SqlCommand cmd = new SqlCommand(query, con, trans);

                    cmd.Parameters.AddWithValue("@customer", customerID);

                    int orderID = Convert.ToInt32(cmd.ExecuteScalar());

                    foreach (DataRow row in orderItems.Rows)
                    {
                        string detailQuery = @"INSERT INTO OrderDetails
                        (OrderID, MenuItemID, Quantity, UnitPrice)
                        VALUES (@order, @item, @qty, @price)";

                        SqlCommand detailCmd =
                            new SqlCommand(detailQuery, con, trans);

                        detailCmd.Parameters.AddWithValue("@order", orderID);
                        detailCmd.Parameters.AddWithValue("@item", row["MenuItemID"]);
                        detailCmd.Parameters.AddWithValue("@qty", row["Quantity"]);
                        detailCmd.Parameters.AddWithValue("@price", row["Price"]);

                        detailCmd.ExecuteNonQuery();
                    }

                    trans.Commit();

                    lastOrderID = orderID;
                    lastTotal = total;

                    MessageBox.Show(
                        "Order Placed Successfully!\nOrder ID: "
                        + orderID + "\nTotal: " + total);

                    orderItems.Clear();
                    txtPrice.Clear();
                    txtFoodName.Clear();
                    txtQuantity.Clear();
                }
                catch (Exception ex)
                {
                    if (trans != null)
                        trans.Rollback();

                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            if (lastOrderID == 0)
            {
                MessageBox.Show("Place an order first");
                return;
            }

            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    string query = @"INSERT INTO Payments
                    (OrderID, PaymentDate, Amount, PaymentMethod, PaymentStatus)
                    VALUES (@order, GETDATE(), @amount, 'Cash', 'Paid')";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@order", lastOrderID);
                    cmd.Parameters.AddWithValue("@amount", lastTotal);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Payment Successful!\nAmount: " + lastTotal);

                lastOrderID = 0;
                lastTotal = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }

        private void txtFoodName_TextChanged(object sender, EventArgs e) { }
        private void txtPrice_TextChanged(object sender, EventArgs e) { }
        private void txtQuantity_TextChanged(object sender, EventArgs e) { }

        private void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e) { }

        private void dgvOrders_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        { }
    }
}

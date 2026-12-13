using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ResturantManagement
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Controls.Clear();

            Text = "Restaurant Management System";
            Size = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;

            TabControl tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;

            Controls.Add(tabs);

            AddCustomerTab(tabs);
            AddCategoryTab(tabs);
            AddMenuTab(tabs);
            AddOrderTab(tabs);
            AddOrderDetailTab(tabs);
            AddPaymentTab(tabs);
        }

        private void AddCustomerTab(TabControl tabs)
        {
            CreatePage(
                tabs,
                "Customers",
                "SELECT * FROM Customers ORDER BY CustomerID DESC",
                new string[] { "CustomerName", "Phone", "Email", "Address" },
                "INSERT INTO Customers (CustomerName, Phone, Email, Address) VALUES (@CustomerName, @Phone, @Email, @Address)",
                "DELETE FROM Customers WHERE CustomerID = @ID",
                "CustomerID"
            );
        }

        private void AddCategoryTab(TabControl tabs)
        {
            CreatePage(
                tabs,
                "Categories",
                "SELECT * FROM Categories ORDER BY CategoryID DESC",
                new string[] { "CategoryName" },
                "INSERT INTO Categories (CategoryName) VALUES (@CategoryName)",
                "DELETE FROM Categories WHERE CategoryID = @ID",
                "CategoryID"
            );
        }

        private void AddMenuTab(TabControl tabs)
        {
            CreatePage(
                tabs,
                "Menu Items",
                @"SELECT M.MenuItemID, M.ItemName, C.CategoryName,
                         M.Description, M.Price, M.IsAvailable
                  FROM MenuItems M
                  INNER JOIN Categories C ON M.CategoryID = C.CategoryID
                  ORDER BY M.MenuItemID DESC",
                new string[] { "CategoryID", "ItemName", "Description", "Price" },
                @"INSERT INTO MenuItems
                  (CategoryID, ItemName, Description, Price)
                  VALUES (@CategoryID, @ItemName, @Description, @Price)",
                "DELETE FROM MenuItems WHERE MenuItemID = @ID",
                "MenuItemID"
            );
        }

        private void AddOrderTab(TabControl tabs)
        {
            CreatePage(
                tabs,
                "Orders",
                @"SELECT O.OrderID, C.CustomerName, O.CustomerID,
                         O.OrderDate, O.OrderStatus
                  FROM Orders O
                  INNER JOIN Customers C ON O.CustomerID = C.CustomerID
                  ORDER BY O.OrderID DESC",
                new string[] { "CustomerID" },
                "INSERT INTO Orders (CustomerID) VALUES (@CustomerID)",
                null,
                "OrderID"
            );
        }

        private void AddOrderDetailTab(TabControl tabs)
        {
            CreatePage(
                tabs,
                "Order Details",
                @"SELECT OD.OrderDetailID, OD.OrderID, M.ItemName,
                         OD.MenuItemID, OD.Quantity, OD.UnitPrice,
                         (OD.Quantity * OD.UnitPrice) AS Total
                  FROM OrderDetails OD
                  INNER JOIN MenuItems M ON OD.MenuItemID = M.MenuItemID
                  ORDER BY OD.OrderDetailID DESC",
                new string[] { "OrderID", "MenuItemID", "Quantity" },
                @"INSERT INTO OrderDetails (OrderID, MenuItemID, Quantity, UnitPrice)
                  SELECT @OrderID, @MenuItemID, @Quantity, Price
                  FROM MenuItems
                  WHERE MenuItemID = @MenuItemID AND IsAvailable = 1",
                null,
                "OrderDetailID"
            );
        }

        private void AddPaymentTab(TabControl tabs)
        {
            CreatePage(
                tabs,
                "Payments",
                @"SELECT PaymentID, OrderID, PaymentDate, Amount,
                         PaymentMethod, PaymentStatus
                  FROM Payments
                  ORDER BY PaymentID DESC",
                new string[] { "OrderID", "Amount", "PaymentMethod" },
                @"INSERT INTO Payments (OrderID, Amount, PaymentMethod)
                  VALUES (@OrderID, @Amount, @PaymentMethod)",
                null,
                "PaymentID"
            );
        }

        private void CreatePage(
            TabControl tabs,
            string title,
            string selectQuery,
            string[] fields,
            string insertQuery,
            string deleteQuery,
            string idColumn)
        {
            TabPage page = new TabPage(title);

            FlowLayoutPanel inputPanel = new FlowLayoutPanel();
            inputPanel.Dock = DockStyle.Top;
            inputPanel.Height = 125;
            inputPanel.AutoScroll = true;
            inputPanel.Padding = new Padding(10);

            Dictionary<string, TextBox> inputs =
                new Dictionary<string, TextBox>();

            foreach (string field in fields)
            {
                Label label = new Label();
                label.Text = field;
                label.Width = 95;
                label.Height = 25;
                label.TextAlign = ContentAlignment.MiddleLeft;

                TextBox box = new TextBox();
                box.Width = 140;

                inputs.Add(field, box);

                inputPanel.Controls.Add(label);
                inputPanel.Controls.Add(box);
            }

            Button addButton = new Button();
            addButton.Text = "Add";
            addButton.Width = 90;
            addButton.Height = 30;

            Button refreshButton = new Button();
            refreshButton.Text = "Refresh";
            refreshButton.Width = 90;
            refreshButton.Height = 30;

            inputPanel.Controls.Add(addButton);
            inputPanel.Controls.Add(refreshButton);

            if (deleteQuery != null)
            {
                Button deleteButton = new Button();
                deleteButton.Text = "Delete Selected";
                deleteButton.Width = 120;
                deleteButton.Height = 30;

                inputPanel.Controls.Add(deleteButton);

                deleteButton.Click += (sender, e) =>
                {
                    DataGridView grid = page.Controls["dataGrid"] as DataGridView;

                    if (grid == null || grid.CurrentRow == null)
                    {
                        MessageBox.Show("Please select a record first.");
                        return;
                    }

                    object id = grid.CurrentRow.Cells[idColumn].Value;

                    DialogResult result = MessageBox.Show(
                        "Are you sure you want to delete this record?",
                        "Confirm Delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            using (SqlConnection con = DatabaseConnection.GetConnection())
                            {
                                con.Open();

                                SqlCommand cmd = new SqlCommand(deleteQuery, con);
                                cmd.Parameters.AddWithValue("@ID", id);

                                cmd.ExecuteNonQuery();
                            }

                            MessageBox.Show("Record deleted successfully.");
                            LoadData(grid, selectQuery);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message, "Delete Error");
                        }
                    }
                };
            }

            DataGridView dataGrid = new DataGridView();
            dataGrid.Name = "dataGrid";
            dataGrid.Dock = DockStyle.Fill;
            dataGrid.ReadOnly = true;
            dataGrid.AllowUserToAddRows = false;
            dataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            page.Controls.Add(dataGrid);
            page.Controls.Add(inputPanel);

            addButton.Click += (sender, e) =>
            {
                try
                {
                    using (SqlConnection con = DatabaseConnection.GetConnection())
                    {
                        con.Open();

                        SqlCommand cmd = new SqlCommand(insertQuery, con);

                        foreach (string field in fields)
                        {
                            string value = inputs[field].Text.Trim();

                            if (value == "")
                            {
                                cmd.Parameters.AddWithValue("@" + field, DBNull.Value);
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@" + field, value);
                            }
                        }

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Record added successfully.");
                        }
                        else
                        {
                            MessageBox.Show("No record was added. Please check the entered information.");
                        }
                    }

                    foreach (TextBox box in inputs.Values)
                    {
                        box.Clear();
                    }

                    LoadData(dataGrid, selectQuery);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error");
                }
            };

            refreshButton.Click += (sender, e) =>
            {
                LoadData(dataGrid, selectQuery);
            };

            tabs.TabPages.Add(page);

            LoadData(dataGrid, selectQuery);
        }

        private void LoadData(DataGridView grid, string query)
        {
            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    grid.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load data.\n" + ex.Message,
                    "Database Error"
                );
            }
        }
    }
}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace resturantmanagementsystem1
{
    public partial class CustomerForm : Form
    {
        public CustomerForm()
        {
            InitializeComponent();

            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.MultiSelect = false;
            dgvCustomers.ReadOnly = true;
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                string query = "SELECT CustomerID, CustomerName, Phone FROM Customers";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvCustomers.DataSource = dt;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "" || txtPhone.Text.Trim() == "")
            {
                MessageBox.Show("Enter customer name and phone");
                return;
            }

            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                string query = @"INSERT INTO Customers
                (CustomerName, Phone, Email, Address, CreatedAt)
                VALUES (@name, @phone, '', '', GETDATE())";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());

                con.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Customer Saved Successfully!");

                txtName.Clear();
                txtPhone.Clear();

                LoadCustomers();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a customer first");
                return;
            }

            int id = Convert.ToInt32(
                dgvCustomers.SelectedRows[0].Cells["CustomerID"].Value
            );

            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                string query = "DELETE FROM Customers WHERE CustomerID = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Customer Deleted Successfully!");

                LoadCustomers();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

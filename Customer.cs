using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperMarketManagement
{
    public partial class Customer : Form
    {
        public Customer()
        {
            InitializeComponent();
        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            int customerid = int.Parse(textBox1.Text);
            string customername = textBox2.Text;
            string phone = textBox3.Text;
            string address = textBox4.Text;

            string query = "INSERT INTO customers (CustomerID, CustomerName, Phone, Address) VALUES (@CustomerID, @CustomerName, @Phone, @Address)";
            using (MySql.Data.MySqlClient.MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerid);
                    cmd.Parameters.AddWithValue("@CustomerName", customername);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Record Inserted Successfully");
            CustomerData();
        }

        private void CustomerData()
        {
            string query = "SELECT * FROM customers";
            using (MySql.Data.MySqlClient.MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    using (MySql.Data.MySqlClient.MySqlDataAdapter adapter = new MySql.Data.MySqlClient.MySqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView1.DataSource = dataTable;
                    }
                }
            }

        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            int customerid = int.Parse(textBox1.Text);
            string customername = textBox2.Text;
            string phone = textBox3.Text;
            string address = textBox4.Text;

            string query = "UPDATE  customers SET CustomerName=@CustomerName, Phone=@Phone, Address=@Address WHERE CustomerID=@CustomerID";
            using (MySql.Data.MySqlClient.MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerid);
                    cmd.Parameters.AddWithValue("@CustomerName", customername);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Record Updated Successfully");
            CustomerData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {

            int customerid = int.Parse(textBox1.Text);
            

            string query = "DELETE FROM customers WHERE CustomerID=@CustomerID";
            using (MySql.Data.MySqlClient.MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerid);
                    
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Record Deleted Successfully");
            CustomerData();
        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void Customer_Load(object sender, EventArgs e)
        {
            CustomerData();
        }

        private void BtnNew_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
        }
    }
}

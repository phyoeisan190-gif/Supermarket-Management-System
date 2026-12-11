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
    public partial class Order : Form
    {
        public Order()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            int orderid = int.Parse(textBox1.Text);
            int customerid = int.Parse(textBox2.Text);
            int productid = int.Parse(textBox3.Text);
            decimal quantity= decimal.Parse(textBox4.Text);
            decimal amount = decimal.Parse(textBox5.Text);

            string query = "INSERT INTO orders (OrderID, CustomerID, ProductID, Quantity, Amount) VALUES (@OrderID, @CustomerID, @ProductID, @Quantity, @Amount)";
            using (MySql.Data.MySqlClient.MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@OrderID", orderid);
                    cmd.Parameters.AddWithValue("@CustomerID", customerid);
                    cmd.Parameters.AddWithValue("@ProductID", productid);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Record Inserted Successfully");
            OrderData();
        }

        private void Order_Load(object sender, EventArgs e)
        {
            OrderData();
        }
        private void OrderData()
        {
            string query = "SELECT * FROM orders";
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
            int orderid = int.Parse(textBox1.Text);
            int customerid = int.Parse(textBox2.Text);
            int productid = int.Parse(textBox3.Text);
            decimal quantity = decimal.Parse(textBox4.Text);
            decimal amount = decimal.Parse(textBox5.Text);

            string query = "UPDATE orders SET OrderID=@OrderID, CustomerID=@CustomerID, ProductID@ProductID, Quantity=@Quantity, Amount=@Amount WHERE OrderID=@OrderID)";
            using (MySql.Data.MySqlClient.MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@OrderID", orderid);
                    cmd.Parameters.AddWithValue("@CustomerID", customerid);
                    cmd.Parameters.AddWithValue("@ProductID", productid);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Record Updated Successfully");
            OrderData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            int orderid = int.Parse(textBox1.Text);
            
            string query = "DELETE FROM orders WHERE OrderID=@OrderID";
            using (MySql.Data.MySqlClient.MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@OrderID", orderid);
                    
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Record Deleted Successfully");
            OrderData();
        }

        private void BtnNew_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
        }
    }
}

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
    public partial class Products : Form
    {
        public Products()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            int productid = int.Parse(textBox1.Text);
            string productname = textBox2.Text;
            string category = textBox3.Text;
            decimal price = decimal.Parse(textBox4.Text);

            string query = "INSERT INTO products (ProductID, ProductName, Category, Price) VALUES (@ProductID, @ProductName, @Category, @Price)";
            using (MySql.Data.MySqlClient.MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductID", productid);
                    cmd.Parameters.AddWithValue("@ProductName", productname);
                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Record Inserted Successfully");
            ProductData();
        }

        private void ProductData()
        {
            string query = "SELECT * FROM products";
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
            int productid = int.Parse(textBox1.Text);
            string productname = textBox2.Text;
            string category = textBox3.Text;
            decimal price = decimal.Parse(textBox4.Text);

            string query = "UPDATE products SET ProductName=@ProductName, Category=@Category, Price=@Price WHERE ProductID=@ProductID";
            using (MySql.Data.MySqlClient.MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductID", productid);
                    cmd.Parameters.AddWithValue("@ProductName", productname);
                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Record Updated Successfully");
            ProductData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            int productid;
            if (!int.TryParse(textBox1.Text.Trim (),out productid))
            {
                MessageBox.Show("Please ente a valid numeric Product ID.");
                return;
            }


            string query = "DELETE FROM products WHERE ProductID=@ProductID";
            using (MySql.Data.MySqlClient.MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                   
                    cmd.Parameters.AddWithValue("@ProductID", productid);

                  cmd.ExecuteNonQuery();
                    
                }
            }
            MessageBox.Show("Record Deleted Successfully");
            ProductData();
        }

        private void Products_Load(object sender, EventArgs e)
        {
            ProductData();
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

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
    public partial class Inventory : Form
    {
        public Inventory()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            int iid = int.Parse(textBox1.Text);
            int productid = int.Parse(textBox2.Text);
            decimal stockadded = decimal.Parse(textBox3.Text);
            decimal stockremoved = decimal.Parse(textBox4.Text);

            string query = "INSERT INTO inventory (IID, ProductID, StockAdded, StockRemoved) VALUES (@IID, @ProductID, @StockAdded, @StockRemoved)";
            using (MySql.Data.MySqlClient.MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@IID", iid);
                    cmd.Parameters.AddWithValue("@ProductID", productid);
                    cmd.Parameters.AddWithValue("@StockAdded", stockadded);
                    cmd.Parameters.AddWithValue("@StockRemoved", stockremoved);
                    
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Record Inserted Successfully");
            InventoryData();
        }
        private void InventoryData()
        {
            string query = "SELECT * FROM inventory";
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
            int iid = int.Parse(textBox1.Text);


            string query = "UPDATED inventory SET ProductID=@ProductID, StockAdded=@StockAdded, StockRemoved=@StockRemoved WHERE IID=@IID";
            using (MySql.Data.MySqlClient.MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@IID", iid);
                   
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Record Updated Successfully");
            InventoryData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            int iid = int.Parse(textBox1.Text);
            int productid = int.Parse(textBox2.Text);
            decimal stockadded = decimal.Parse(textBox3.Text);
            decimal stockremoved = decimal.Parse(textBox4.Text);

            string query = "DELETED FROM inventory WHERE IID=@IID";
            using (MySql.Data.MySqlClient.MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@IID", iid);
                    cmd.Parameters.AddWithValue("@ProductID", productid);
                    cmd.Parameters.AddWithValue("@StockAdded", stockadded);
                    cmd.Parameters.AddWithValue("@StockRemoved", stockremoved);

                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Record Deleted Successfully");
            InventoryData();
        }

        private void Inventory_Load(object sender, EventArgs e)
        {
            InventoryData();
        }

        private void BtnNew_Click(object sender, EventArgs e)
        {
            textBox1.Text = " ";
            textBox2.Text = " ";
            textBox3.Text = " ";
            textBox4.Text = " ";
        }
    }
 }


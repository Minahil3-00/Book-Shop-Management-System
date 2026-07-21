using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace Bookshop
{
    public partial class Customers : Form
    {
        public Customers()
        {
            InitializeComponent();
            LoadCustomers();
            LoadCustomerIDs();
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void BautTb_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            Books b = new Books();
            b.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Suppliers s = new Suppliers();
            s.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Staff st = new Staff();
            st.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Customers c = new Customers();
            c.Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label11_Click(object sender, EventArgs e)
        {
            Bill bill = new Bill();
            bill.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void Customers_Load(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            Payment payment = new Payment();
            payment.Show();
            this.Hide();
        }

        private void label26_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label24_Click(object sender, EventArgs e)
        {
            Books books = new Books();
            books.Show();
            this.Hide();
        }

        private void label23_Click(object sender, EventArgs e)
        {
            Suppliers suppliers = new Suppliers();
            suppliers.Show();
            this.Hide();
        }

        private void label21_Click(object sender, EventArgs e)
        {
            Staff staff = new Staff();
            staff.Show();
            this.Hide();
        }

        private void label20_Click(object sender, EventArgs e)
        {
           
        }

        private void label19_Click(object sender, EventArgs e)
        {
            Payment pay = new Payment();
            pay.Show();
            this.Hide();
        }

        private void label18_Click(object sender, EventArgs e)
        {
            Bill bill = new Bill();
            bill.Show();
            this.Hide();
        }

        private void label17_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
        }

        private void label25_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string conString = "User Id=dbsspr3c;Password=123;Data Source=localhost/xe;";
            string selectedID = cmbCustomerID.SelectedItem.ToString();

            using (OracleConnection con = new OracleConnection(conString))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("SELECT * FROM Customer WHERE CustomerID = :id", con);
                cmd.Parameters.Add(":id", selectedID);

                OracleDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtCustomerName.Text = reader["Name"].ToString();
                    txtEmail.Text = reader["Email"].ToString();
                    txtPayment.Text = reader["Payment"].ToString();
                }
            }
        }



        private void savebtn_Click(object sender, EventArgs e)
        {
            string conString = "User Id=dbsspr3c;Password=123;Data Source=localhost/xe;";
            using (OracleConnection con = new OracleConnection(conString))
            {
                con.Open();
                OracleTransaction transaction = con.BeginTransaction();

                OracleCommand cmd = new OracleCommand("INSERT INTO Customer VALUES (:id, :name,:email, :payment)", con);
                
                cmd.Transaction = transaction;

                cmd.Parameters.Add(":id", cmbCustomerID.Text); // get new ID
                cmd.Parameters.Add(":name", txtCustomerName.Text);
                cmd.Parameters.Add(":email", txtEmail.Text);
                cmd.Parameters.Add(":payment", txtPayment.Text);
                cmd.ExecuteNonQuery();
                transaction.Commit();
                MessageBox.Show("Customer data saved sucessfully");
                LoadCustomers();
                LoadCustomerIDs(); // refresh combo
                
            }
        }

        private void LoadCustomerIDs()
        {
            string conString = "User Id=dbsspr3c;Password=123;Data Source=localhost/xe;";
            using (OracleConnection con = new OracleConnection(conString))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("SELECT CustomerID FROM Customer", con);
                OracleDataReader reader = cmd.ExecuteReader();

                cmbCustomerID.Items.Clear();
                while (reader.Read())
                {
                    cmbCustomerID.Items.Add(reader["CustomerID"].ToString());
                }
            }
        }





        private void editbtn_Click(object sender, EventArgs e)
        {
            string conString = "User Id=dbsspr3c;Password=123;Data Source=localhost/xe;";
            using (OracleConnection con = new OracleConnection(conString))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand(
                    "UPDATE Customer SET  Name = :name,  Email = :email, Payment = :payment WHERE CustomerID = :id", con);

                cmd.Parameters.Add(":id", cmbCustomerID.Text);
                cmd.Parameters.Add(":name", txtCustomerName.Text);
                cmd.Parameters.Add(":email", txtEmail.Text);
                cmd.Parameters.Add(":payment", txtPayment.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Customer updated.");
              
                LoadCustomerIDs();
                LoadCustomers();
            }
        }

        private void resetbtn_Click(object sender, EventArgs e)
        {

            if (cmbCustomerID.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Customer ID to delete.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this customer?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                string conString = "User Id=dbsspr3c;Password=123;Data Source=localhost/xe;";
                using (OracleConnection con = new OracleConnection(conString))
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand("DELETE FROM Customer WHERE CustomerID = :id", con);
                    cmd.Parameters.Add(":id", cmbCustomerID.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer deleted.");
                }
            }

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public void LoadCustomers()
        {
            string connStr = "User Id=dbsspr3c;Password=123;Data Source=localhost:1521/XE;";
            using (OracleConnection conn = new OracleConnection(connStr))
            {

                conn.Open();
                OracleDataAdapter adapter = new OracleDataAdapter("SELECT * FROM Customer", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
                dataGridView1.Refresh();

            }
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            Sales sales = new Sales();
            sales.Show();
            this.Hide();
        }

    }
}



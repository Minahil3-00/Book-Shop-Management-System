using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Microsoft.VisualBasic.ApplicationServices;
using Oracle.ManagedDataAccess.Client;


namespace Bookshop
{
    public partial class Suppliers : Form
    {
        string connString = "User Id=dbsspr3c;Password=123;Data Source=localhost:1521/xe;";

        public Suppliers()
        {
            InitializeComponent();
            LoadSuppliers();
            LoadSupplierIDs();
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {
            Application.Exit();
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

        private void label11_Click(object sender, EventArgs e)
        {
            Bill bill = new Bill();
            bill.Show();
            this.Hide();
        }

        private void label15_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void Suppliers_Load(object sender, EventArgs e)
        {

        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connString))
            {
                conn.Open();
                string query = "INSERT INTO Suppliers (SupplierID, SupplierName, Address, ContactNo, Email) VALUES (:id, :name, :addr, :contact, :email)";
                OracleCommand cmd = new OracleCommand(query, conn);
                cmd.Parameters.Add(":id", combosup.Text);
                cmd.Parameters.Add(":name", supname.Text);
                cmd.Parameters.Add(":addr", supaddress.Text);
                cmd.Parameters.Add(":contact", supcontact.Text);
                cmd.Parameters.Add(":email", supemail.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Supplier added successfully.");
                LoadSuppliers();
                LoadSupplierIDs();
            }
        }

        private void editbtn_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connString))
            {
                conn.Open();
                string query = "UPDATE Suppliers SET SupplierName=:name, Address=:addr, ContactNo=:contact, Email=:email WHERE SupplierID=:id";
                OracleCommand cmd = new OracleCommand(query, conn);
                cmd.Parameters.Add(":name", supname.Text);
                cmd.Parameters.Add(":addr", supaddress.Text);
                cmd.Parameters.Add(":contact", supcontact.Text);
                cmd.Parameters.Add(":email", supemail.Text);
                cmd.Parameters.Add(":id", combosup.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Supplier updated successfully.");
                LoadSuppliers();
             
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label26_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label17_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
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
            Customers customers = new Customers();
            customers.Show();
            this.Hide();
        }

        private void label19_Click(object sender, EventArgs e)
        {
            Payment payment = new Payment();
            payment.Show();
            this.Hide();
        }

        private void label18_Click(object sender, EventArgs e)
        {
            Bill bill = new Bill();
            bill.Show();
            this.Hide();
        }
        private void LoadSuppliers()
        {
            using (OracleConnection conn = new OracleConnection(connString))
            {
                conn.Open();
                string query = "SELECT * FROM Suppliers ORDER BY SupplierID";
                OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;  // Your DataGridView name
            }
        }
        private void LoadSupplierIDs()
        {
            using (OracleConnection conn = new OracleConnection(connString))
            {
                conn.Open();
                string query = "SELECT SupplierID FROM Suppliers ORDER BY SupplierID";
                OracleCommand cmd = new OracleCommand(query, conn);
                OracleDataReader reader = cmd.ExecuteReader();

                combosup.Items.Clear();
                while (reader.Read())
                {
                    combosup.Items.Add(reader["SupplierID"].ToString());
                }
            }
        }


        private void createbtn_Click(object sender, EventArgs e)
        {
          
            combosup.Text = "";
            supname.Text = "";
            supaddress.Text = "";
            supcontact.Text = "";
            supemail.Text = "";
        }

        

        private void resetbtn_Click(object sender, EventArgs e)
        {
            if (combosup.Text == "")
            {
                MessageBox.Show("Select a Supplier ID to delete.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure to delete this supplier?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                using (OracleConnection conn = new OracleConnection(connString))
                {
                    conn.Open();
                    string query = "DELETE FROM Suppliers WHERE SupplierID = :id";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add(":id", combosup.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Supplier deleted.");
                    LoadSuppliers();
                    LoadSupplierIDs();
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                combosup.Text = row.Cells["SupplierID"].Value.ToString();
                supname.Text = row.Cells["SupplierName"].Value.ToString();
                supaddress.Text = row.Cells["Address"].Value.ToString();
                supcontact.Text = row.Cells["ContactNo"].Value.ToString();
                supemail.Text = row.Cells["Email"].Value.ToString();
            }
        }

        private void label25_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void Sup1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            Sales sales = new Sales();
            sales.Show();
            this.Hide();
        }
    }
}




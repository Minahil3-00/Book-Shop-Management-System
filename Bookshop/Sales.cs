using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace Bookshop
{
    public partial class Sales : Form
    {
        String connStr = "User Id=dbsspr3c;Password=123;Data Source=localhost:1521/XE;";
        public Sales()
        {
            InitializeComponent();
            LoadSalesIDs();
            LoadBillIDs();
            LoadBookIDs();
            LoadSalesGrid();

        }

        private void label26_Click(object sender, EventArgs e)
        {

        }

        private void label25_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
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

        private void label1_Click(object sender, EventArgs e)
        {
            Sales sales = new Sales();
            sales.Show();
            this.Hide();
        }

        private void label17_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label25_Click_1(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void label26_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label24_Click(object sender, EventArgs e)
        {
            Books books = new Books();
            books.Show();
            this.Hide();
        }

        private void label23_Click_1(object sender, EventArgs e)
        {
            Suppliers suppliers = new Suppliers();
            suppliers.Show();
            this.Hide();
        }

        private void label21_Click_1(object sender, EventArgs e)
        {
            Staff staff = new Staff();
            staff.Show();
            this.Hide();
        }

        private void label20_Click_1(object sender, EventArgs e)
        {
            Customers customers = new Customers();
            customers.Show();
            this.Hide();
        }

        private void label19_Click_1(object sender, EventArgs e)
        {
            Payment payment = new Payment();
            payment.Show();
            this.Hide();
        }

        private void label18_Click_1(object sender, EventArgs e)
        {
            Bill bill = new Bill();
            bill.Show();
            this.Hide();
        }

        private void label14_Click(object sender, EventArgs e)
        {
            Sales sales = new Sales();
            sales.Show();
            this.Hide();
        }

        private void label17_Click_1(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show(); this.Hide();

        }

        private void savebtn_Click(object sender, EventArgs e)
        {

            if (cmbsales.Text == "" || combobill.Text == "" || combobook.Text == "" || quantitysold.Text == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();

                // Check if Sales record exists
                OracleCommand checkCmd = new OracleCommand("SELECT * FROM Sales WHERE SalesID = :id", conn);
                checkCmd.Parameters.Add(":id", cmbsales.Text);
                OracleDataReader dr = checkCmd.ExecuteReader();

                if (dr.Read())
                {
                    MessageBox.Show("Sales ID already exists.");
                    return;
                }

                dr.Close();

                OracleCommand cmd = new OracleCommand(
                    "INSERT INTO Sales (SalesID, BillID, BookID, QuantitySold) VALUES (:sid, :bid, :book, :qty)", conn);
                cmd.Parameters.Add(":sid", cmbsales.Text);
                cmd.Parameters.Add(":bid", combobill.Text);
                cmd.Parameters.Add(":book", combobook.Text);
                cmd.Parameters.Add(":qty", quantitysold.Text);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Sales record saved.");
            LoadSalesIDs();
            LoadSalesGrid();

        }

        private void resetbtn_Click(object sender, EventArgs e)
        {
            if (cmbsales.Text == "")
            {
                MessageBox.Show("Select Sales ID to delete.");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure to delete this sale?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand("DELETE FROM Sales WHERE SalesID = :sid", conn);
                    cmd.Parameters.Add(":sid", cmbsales.Text);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Sale deleted.");
                LoadSalesIDs();
                LoadSalesGrid();
                
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (cmbsales.Text == "")
            {
                MessageBox.Show("Select Sales ID to delete.");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure to delete this sale?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand("DELETE FROM Sales WHERE SalesID = :sid", conn);
                    cmd.Parameters.Add(":sid", cmbsales.Text);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Sale deleted.");
                LoadSalesIDs();
                LoadSalesGrid();
                
            }
        }

        private void editbtn_Click(object sender, EventArgs e)
        {
            if (cmbsales.Text == "")
            {
                MessageBox.Show("Select Sales ID to edit.");
                return;
            }

            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();

                OracleCommand cmd = new OracleCommand(
                    "UPDATE Sales SET BillID = :bid, BookID = :book, QuantitySold = :qty WHERE SalesID = :sid", conn);
                cmd.Parameters.Add(":bid", combobill.Text);
                cmd.Parameters.Add(":book", combobook.Text);
                cmd.Parameters.Add(":qty", quantitysold.Text);
                cmd.Parameters.Add(":sid", cmbsales.Text);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Sales record updated.");
            LoadSalesGrid();
        }
        
      

        private void createbtn_Click(object sender, EventArgs e)
        {
            cmbsales.Text = "";
            combobook.Text = "";
            combobill.Text = "";
            quantitysold.Text = "";
        }
        private void LoadSalesIDs()
        {
            cmbsales.Items.Clear();
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand("SELECT SalesID FROM Sales", conn);
                OracleDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                   cmbsales.Items.Add(dr["SalesID"].ToString());
                }
            }
        }

        private void LoadBillIDs()
        {
            combobill.Items.Clear();
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand("SELECT BillID FROM BillDetails", conn);
                OracleDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    combobill.Items.Add(dr["BillID"].ToString());
                }
            }
        }

        private void LoadBookIDs()
        {
            combobook.Items.Clear();
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand("SELECT BookID FROM BookStock", conn);
                OracleDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    combobook.Items.Add(dr["BookID"].ToString());
                }
            }
        }

        private void LoadSalesGrid()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleDataAdapter adapter = new OracleDataAdapter("SELECT * FROM Sales", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
    }
}

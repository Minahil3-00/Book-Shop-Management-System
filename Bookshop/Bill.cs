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
    public partial class Bill : Form
    {
        string connStr = "User Id=dbsspr3c;Password=123;Data Source=localhost:1521/XE;";
        public Bill()
        {

            InitializeComponent();
            LoadBillIds();
            LoadCustomerIds();
            LoadBillsIntoGrid();

        }

        private void scontact_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            Books books = new Books();
            books.Show();
            this.Hide();

        }

        private void label11_Click(object sender, EventArgs e)
        {
            Bill b = new Bill();
            b.Show();
            this.Hide();
        }

        private void label13_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void Bill_Load(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Suppliers suppliers = new Suppliers();
            suppliers.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Staff s = new Staff();
            s.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Customers customers = new Customers();
            customers.Show();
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

        private void label24_Click(object sender, EventArgs e)
        {
            Books books = new Books();
            books.Show();
            this.Hide();
        }

        private void label23_Click(object sender, EventArgs e)
        {
            Suppliers s = new Suppliers();
            s.Show();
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
            Customers customer = new Customers();
            customer.Show();
            this.Hide();
        }

        private void label19_Click(object sender, EventArgs e)
        {
            Payment pay = new Payment();
            pay.Show();
            this.Hide();
        }

        private void label18_Click(object sender, EventArgs e)
        {
           

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void label25_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void LoadBillIDs()
        {
        }

        private void LoadCustomerIDs()
        {
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            
            if (combobillid.Text == "")
            {
                MessageBox.Show("Please enter a Bill ID.");
                return;
            }

            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();

                // Check if Bill already exists
                OracleCommand checkCmd = new OracleCommand("SELECT * FROM BillDetails WHERE BillID = :id", conn);
                checkCmd.Parameters.Add(":id", combobillid.Text);

                OracleDataReader dr = checkCmd.ExecuteReader();

                if (dr.Read())
                {
                    // If exists, populate form
                    cmbCustomerID.Text = dr["CustomerID"].ToString();
                    datePicker1.Value = Convert.ToDateTime(dr["BillDate"]);
                    totalamount.Text = dr["TotalAmount"].ToString();
                    MessageBox.Show("Bill already exists. Loaded details.");
                }
                else
                {
                    // Insert new Bill if not found
                    dr.Close(); // Must close reader before executing another command on same connection

                    OracleCommand Cmd = new OracleCommand(
                        "INSERT INTO BillDetails (BillID, CustomerID, BillDate, TotalAmount) VALUES (:id, :custID, :date, :amount)", conn);

                    Cmd.Parameters.Add(":id", combobillid.Text);
                    Cmd.Parameters.Add(":custID", cmbCustomerID.Text);
                    Cmd.Parameters.Add(":date", datePicker1.Value);
                    Cmd.Parameters.Add(":amount", totalamount.Text);

                    int rows = Cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("New bill inserted successfully.");
                        LoadBillIds();       // Refresh bill ID combo
                        LoadBillsIntoGrid(); // Refresh grid
                    }
                    else
                    {
                        MessageBox.Show("Insert failed.");
                    }
                }
            }
        }

               

        private void cmbCustomerID_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void editbtn_Click(object sender, EventArgs e)
        {
            if (cmbCustomerID.Text == "")
            {
                MessageBox.Show("Select a Bill ID to edit.");
                return;
            }

            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand("UPDATE BillDetails SET CustomerID = :cid, BillDate = :bdate, TotalAmount = :pay WHERE BillID = :id", conn);
                cmd.Parameters.Add(":cid", cmbCustomerID.Text);
                cmd.Parameters.Add(":bdate", datePicker1.Value);
                cmd.Parameters.Add(":pay", totalamount.Text);
                cmd.Parameters.Add(":id", combobillid.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Bill Updated Successfully!");
                LoadBillsIntoGrid();
            }
        }

        private void resetbtn_Click(object sender, EventArgs e)
        {
            if (combobillid.SelectedIndex == -1 || string.IsNullOrWhiteSpace(combobillid.Text))
            {
                MessageBox.Show("Select a Bill ID to delete.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure to delete this Bill?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();

                    // First delete from dependent table if applicable (e.g., Payment or Sales)

                    // Delete from BillDetails
                    OracleCommand cmd = new OracleCommand("DELETE FROM BillDetails WHERE BillID = :id", conn);
                    cmd.Parameters.Add(":id", combobillid.Text);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Bill Deleted.");

            }
        }
        
        
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void label14_Click(object sender, EventArgs e)
        {
            Sales sales = new Sales();
            sales.Show();
            this.Hide();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
        private void LoadBillIds()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand("SELECT BillID FROM BillDetails", conn);
                OracleDataReader dr = cmd.ExecuteReader();
                combobillid.Items.Clear();
                while (dr.Read())
                {
                    combobillid.Items.Add(dr["BillID"].ToString());
                }
            }
        }
        private void LoadCustomerIds()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand("SELECT CustomerID FROM Customer", conn);
                OracleDataReader dr = cmd.ExecuteReader();
                cmbCustomerID.Items.Clear();
                while (dr.Read())
                {
                    cmbCustomerID.Items.Add(dr["CustomerID"].ToString());
                }
            }
        }

        private void createbtn_Click(object sender, EventArgs e)
        {
            if (cmbCustomerID.Text == "" || totalamount.Text == "")
            {
                MessageBox.Show("Please enter all required fields.");
                return;
            }

            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand("INSERT INTO BillDetails (BillID, CustomerID, billDate, TotalAmount) VALUES (:id, :cid, :bdate, :pay)", conn);
                cmd.Parameters.Add(":id", combobillid.Text);
                cmd.Parameters.Add(":cid", cmbCustomerID.Text);
                cmd.Parameters.Add(":bdate", datePicker1.Value);
                cmd.Parameters.Add(":pay", totalamount.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Bill Created Successfully!");
                LoadBillIds();
                LoadBillsIntoGrid();
            }
        }
        private void LoadBillsIntoGrid()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleDataAdapter adapter = new OracleDataAdapter("SELECT * FROM BillDetails", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

    }
}


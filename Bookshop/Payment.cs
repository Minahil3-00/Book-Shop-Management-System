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
    public partial class Payment : Form
    {
        String connStr = "User Id=dbsspr3c;Password=123;Data Source=localhost:1521/XE;";
        public Payment()
        {
            InitializeComponent();
            LoadPaymentIDs();
            LoadBillIDs();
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
            Suppliers suppliers = new Suppliers();
            suppliers.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Staff staff = new Staff();
            staff.Show();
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

        private void label11_Click(object sender, EventArgs e)
        {
            Bill bill = new Bill();
            bill.Show();
            this.Hide();
        }

        private void label13_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void Payment_Load(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void label26_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label17_Click(object sender, EventArgs e)
        {
            Login log = new Login();
            log.Show();
            this.Hide();
        }

        private void label18_Click(object sender, EventArgs e)
        {
            Bill b = new Bill();
            b.Show();
            this.Hide();
        }

        private void label19_Click(object sender, EventArgs e)
        {
            Payment pay = new Payment();
            pay.Show();
            this.Hide();
        }

        private void label20_Click(object sender, EventArgs e)
        {
            Customers customers = new Customers();
            customers.Show();
            this.Hide();
        }

        private void label21_Click(object sender, EventArgs e)
        {
            Staff staff = new Staff();
            staff.Show();
            this.Hide();
        }

        private void label23_Click(object sender, EventArgs e)
        {
            Suppliers suppliers = new Suppliers();
            suppliers.Show();
            this.Hide();
        }

        private void label24_Click(object sender, EventArgs e)
        {
            Books books = new Books();
            books.Show();
            this.Hide();
        }

        private void label25_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void label14_Click(object sender, EventArgs e)
        {
            Sales sales = new Sales();
            sales.Show();
            this.Hide();
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand(
                    "INSERT INTO Payment (PaymentID, BillID, Amount_Paid, Status) VALUES (:pid, :bid, :amt, :status)", con);

                cmd.Parameters.Add(":pid", combopayment.Text);
                cmd.Parameters.Add(":bid", combobill.Text);
                cmd.Parameters.Add(":amt", Convert.ToDecimal(amount.Text));
                cmd.Parameters.Add(":status", combostatus.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Payment saved.");
                LoadPaymentIDs();
                LoadPayments();
            }
        }
        private void LoadPayments()
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleDataAdapter adapter = new OracleDataAdapter("SELECT * FROM Payment", con);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void resetbtn_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("DELETE FROM Payment WHERE PaymentID=:pid", con);
                cmd.Parameters.Add(":pid", combopayment.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Payment deleted.");
                LoadPayments();
                LoadPaymentIDs();
            }
        }

        private void editbtn_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(combopayment.Text))
            {
                MessageBox.Show("Please select a Payment ID to edit.");
                return;
            }

            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand(
                        "UPDATE Payment SET BillID = :bid, Amount_Paid = :amt, Status = :status WHERE PaymentID = :pid", con);

                    cmd.Parameters.Add(":bid", combobill.Text);
                    cmd.Parameters.Add(":amt", Convert.ToDecimal(amount.Text));
                    cmd.Parameters.Add(":status", combostatus.Text);
                    cmd.Parameters.Add(":pid", combopayment.Text);

                    int rowsUpdated = cmd.ExecuteNonQuery();
                    if (rowsUpdated > 0)
                    {
                        MessageBox.Show("Payment updated successfully.");
                        LoadPayments();
                    }
                    else
                    {
                        MessageBox.Show("No matching Payment ID found.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        
        private void LoadBillIDs()
        {
            combobill.Items.Clear();
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("SELECT BillID FROM BillDetails", con);
                OracleDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    combobill.Items.Add(dr["BillID"].ToString());
                }
            }
        }
        private void LoadPaymentIDs()
        {
            combopayment.Items.Clear();
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("SELECT PaymentID FROM Payment", con);
                OracleDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                   combopayment.Items.Add(dr["PaymentID"].ToString());
                }
            }
        }


    }
}

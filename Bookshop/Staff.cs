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
using Oracle.ManagedDataAccess.Client;

namespace Bookshop
{
    public partial class Staff : Form
    {
        public Staff()
        {
            InitializeComponent();
            LoadStaff();
            LoadStaffIDs();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Books b = new Books();
            b.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Suppliers s = new Suppliers();
            s.Show();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Staff st = new Staff();
            st.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Customers c = new Customers();
            c.Show();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            string conString = "User Id=dbsspr3c;Password=123;Data Source=localhost/xe;";
            using (OracleConnection con = new OracleConnection(conString))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand(
                    "INSERT INTO Staff (StaffID, Name, Contact, Role, Address) VALUES (:id, :name, :contact, :role, :address)", con);
                cmd.Parameters.Add(":id", comboboxid.Text);
                cmd.Parameters.Add(":name", sname.Text);
                cmd.Parameters.Add(":contact", scontact.Text);
                cmd.Parameters.Add(":role", srole.Text);
                cmd.Parameters.Add(":address", saddres.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Staff saved.");
                LoadStaff();
                LoadStaffIDs();
            }
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            Books books = new Books();
            books.Show();
            this.Hide();
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
            Suppliers s = new Suppliers();
            s.Show();
            this.Hide();
        }

        private void label3_Click_1(object sender, EventArgs e)
        {
            Staff staff = new Staff();
            staff.Show();
            this.Hide();
        }

        private void label4_Click_1(object sender, EventArgs e)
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Staff_Load(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void label26_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label25_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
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

        private void label17_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            string conString = "User Id=dbsspr3c;Password=123;Data Source=localhost/xe;";
            string selectedID = comboboxid.SelectedItem.ToString();
            using (OracleConnection con = new OracleConnection(conString))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("SELECT * FROM Staff WHERE StaffID = :id", con);
                cmd.Parameters.Add(":id", selectedID);

                OracleDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    sname.Text = reader["Name"].ToString();
                    scontact.Text = reader["Contact"].ToString();
                    srole.Text = reader["Role"].ToString();
                    saddres.Text = reader["Address"].ToString();
                }
            }
        }
        private void LoadStaffIDs()
        {
            string conString = "User Id=dbsspr3c;Password=123;Data Source=localhost/xe;";
            using (OracleConnection con = new OracleConnection(conString))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("SELECT StaffID FROM Staff", con);
                OracleDataReader reader = cmd.ExecuteReader();

                comboboxid.Items.Clear();
                while (reader.Read())
                {
                    comboboxid.Items.Add(reader["StaffID"].ToString());
                }
            }
        }

        private void LoadStaff()
        {
            string conString = "User Id=dbsspr3c;Password=123;Data Source=localhost/xe;";
            using (OracleConnection conn = new OracleConnection(conString))
            {
                conn.Open();
                OracleDataAdapter adapter = new OracleDataAdapter("SELECT * FROM Staff", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void editbtn_Click(object sender, EventArgs e)
        {
            string conString = "User Id=dbsspr3c;Password=123;Data Source=localhost/xe;";
            using (OracleConnection con = new OracleConnection(conString))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand(
                    "UPDATE Staff SET Name = :name, Contact = :contact, Role = :role, Address = :address WHERE StaffID = :id", con);
                cmd.Parameters.Add(":name", sname.Text);
                cmd.Parameters.Add(":contact", scontact.Text);
                cmd.Parameters.Add(":role", srole.Text);
                cmd.Parameters.Add(":address", saddres.Text);
                cmd.Parameters.Add(":id", comboboxid.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Staff updated.");
                LoadStaff();
            }
        }

        private void resetbtn_Click(object sender, EventArgs e)
        {
            if (comboboxid.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Staff ID to delete.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this Staff record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                string conString = "User Id=dbsspr3c;Password=123;Data Source=localhost/xe;";
                using (OracleConnection con = new OracleConnection(conString))
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand("DELETE FROM Staff WHERE StaffID = :id", con);
                    cmd.Parameters.Add(":id", comboboxid.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Staff record deleted successfully.");
                    }
                    else
                    {
                        MessageBox.Show("No matching Staff record found to delete.");
                    }

                    LoadStaff();
                    LoadStaffIDs();
                }
            }
            }

        private void label14_Click(object sender, EventArgs e)
        {
            Sales sales = new Sales();
            sales.Show();
            this.Hide();
        }
    }
}

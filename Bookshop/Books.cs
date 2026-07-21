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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Bookshop
{
    public partial class Books : Form
    {
        public Books()
        {
            InitializeComponent();
            LoadBookIDs();
            LoadBooks();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            Staff st = new Staff();
            st.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void resetbtn_Click(object sender, EventArgs e)
        {
        
            if (combobook.SelectedIndex != -1)
            {
                DialogResult result = MessageBox.Show("Do you want to delete this book?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    string conString = "User Id=dbsspr3c;Password=123;Data Source=localhost:1521/xe;";
                    try
                    {
                        using (OracleConnection con = new OracleConnection(conString))
                        {
                            con.Open();
                            OracleCommand cmd = new OracleCommand("DELETE FROM BookStock WHERE BookID = :id", con);
                            cmd.Parameters.Add(":id", combobook.Text);
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Book deleted successfully.");
                                LoadBooks();
                                LoadBookIDs();
                                
                            }
                            else
                            {
                                MessageBox.Show("Book not found or already deleted.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting book: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a book to delete.");
            }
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

        private void label4_Click(object sender, EventArgs e)
        {
            Customers c = new Customers();
            c.Show();
            this.Hide();
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click_1(object sender, EventArgs e)
        {

        }

        private void savebtn_Click(object sender, EventArgs e)
        {
          
            string conString = "User Id=dbsspr3c;Password=123;Data Source=localhost/xe;";

            try
            {
                using (OracleConnection con = new OracleConnection(conString))
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand(
                        "INSERT INTO BookStock (BookID, Title, Author, Publisher, Quantity, Price) VALUES (:p_id, :p_title, :p_author, :p_publisher, :p_qty, :p_price)", con);

                    cmd.Parameters.Add(":p_id", combobook.Text);
                    cmd.Parameters.Add(":p_title", Btitle.Text);
                    cmd.Parameters.Add(":p_author", Bauthor.Text);
                    cmd.Parameters.Add(":p_publisher", Bpublisher.Text);

                    // Parse numeric values safely
                    int quantity = 0;
                    decimal price = 0;

                    if (!int.TryParse(qtytab.Text, out quantity))
                    {
                        MessageBox.Show("Invalid quantity.");
                        return;
                    }

                    if (!decimal.TryParse(pricetb.Text, out price))
                    {
                        MessageBox.Show("Invalid price.");
                        return;
                    }

                    cmd.Parameters.Add(":p_qty", quantity);
                    cmd.Parameters.Add(":p_price", price);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Book saved.");

                    LoadBooks();
                    LoadBookIDs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving book: " + ex.Message);
            }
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

        private void Books_Load(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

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

        private void label17_Click(object sender, EventArgs e)
        {
            Login log = new Login();
            log.Show();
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
            Payment payments = new Payment();
            payments.Show();
            this.Hide();
        }

        private void label18_Click(object sender, EventArgs e)
        {
            Bill bill = new Bill();
            bill.Show();
            this.Hide();
        }

        private void label25_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }
        private void LoadBookIDs()
        {
            string conString = "User Id=dbsspr3c;Password=123;Data Source=localhost/xe;";
            using (OracleConnection con = new OracleConnection(conString))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("SELECT BookID FROM BookStock", con);
                OracleDataReader reader = cmd.ExecuteReader();

                combobook.Items.Clear();
                while (reader.Read())
                {
                    combobook.Items.Add(reader["BookID"].ToString());
                }
            }
        }
        private void LoadBooks()
        {
            string conString = "User Id=dbsspr3c;Password=123;Data Source=localhost/xe;";
            using (OracleConnection con = new OracleConnection(conString))
            {
                con.Open();
                OracleDataAdapter da = new OracleDataAdapter("SELECT * FROM BookStock", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void editbtn_Click(object sender, EventArgs e)
        {
            string conString = "User Id=dbsspr3c;Password=123;Data Source=localhost/xe;";
            using (OracleConnection con = new OracleConnection(conString))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("UPDATE BookStock SET Title=:title, Author=:author, Publisher=:publisher, Quantity=:qty, Price=:price WHERE BookID=:id", con);
                cmd.Parameters.Add(":title", Btitle.Text);
                cmd.Parameters.Add(":author", Bauthor.Text);
                cmd.Parameters.Add(":publisher", Bpublisher.Text);
                cmd.Parameters.Add(":qty", qtytab.Text);
                cmd.Parameters.Add(":price", pricetb.Text);
                cmd.Parameters.Add(":id", combobook.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Book updated.");
                LoadBooks();
            }
        }

        private void combobook_SelectedIndexChanged(object sender, EventArgs e)
        {
            string conString = "User Id=dbsspr3c;Password=123;Data Source=localhost/xe;";
            using (OracleConnection con = new OracleConnection(conString))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("SELECT * FROM BookStock WHERE BookID = :id", con);
                cmd.Parameters.Add(":id", combobook.SelectedItem.ToString());

                OracleDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Btitle.Text = reader["Title"].ToString();
                    Bauthor.Text = reader["Author"].ToString();
                    Bpublisher.Text = reader["Publisher"].ToString();
                    qtytab.Text = reader["Quantity"].ToString();
                    pricetb.Text = reader["Price"].ToString();
                }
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

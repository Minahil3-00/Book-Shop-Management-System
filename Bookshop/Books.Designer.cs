namespace Bookshop
{
    partial class Books
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Books));
            panel2 = new Panel();
            combobook = new ComboBox();
            Bpublisher = new TextBox();
            label16 = new Label();
            Bauthor = new TextBox();
            dataGridView1 = new DataGridView();
            label14 = new Label();
            label12 = new Label();
            resetbtn = new Button();
            label5 = new Label();
            createbtn = new Button();
            pricetb = new TextBox();
            editbtn = new Button();
            qtytab = new TextBox();
            savebtn = new Button();
            label6 = new Label();
            label9 = new Label();
            Btitle = new TextBox();
            pictureBox1 = new PictureBox();
            label7 = new Label();
            label13 = new Label();
            panel1 = new Panel();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            panel3 = new Panel();
            label17 = new Label();
            label18 = new Label();
            label19 = new Label();
            label20 = new Label();
            label21 = new Label();
            label22 = new Label();
            label23 = new Label();
            label24 = new Label();
            label25 = new Label();
            label26 = new Label();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.PeachPuff;
            panel2.Controls.Add(combobook);
            panel2.Controls.Add(Bpublisher);
            panel2.Controls.Add(label16);
            panel2.Controls.Add(Bauthor);
            panel2.Controls.Add(dataGridView1);
            panel2.Controls.Add(label14);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(resetbtn);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(createbtn);
            panel2.Controls.Add(pricetb);
            panel2.Controls.Add(editbtn);
            panel2.Controls.Add(qtytab);
            panel2.Controls.Add(savebtn);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(Btitle);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label13);
            panel2.Location = new Point(226, 33);
            panel2.Name = "panel2";
            panel2.Size = new Size(887, 568);
            panel2.TabIndex = 5;
            // 
            // combobook
            // 
            combobook.FormattingEnabled = true;
            combobook.Location = new Point(31, 131);
            combobook.Name = "combobook";
            combobook.Size = new Size(73, 23);
            combobook.TabIndex = 46;
            combobook.SelectedIndexChanged += combobook_SelectedIndexChanged;
            // 
            // Bpublisher
            // 
            Bpublisher.Location = new Point(448, 131);
            Bpublisher.Name = "Bpublisher";
            Bpublisher.Size = new Size(135, 23);
            Bpublisher.TabIndex = 35;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 12F);
            label16.ForeColor = Color.Black;
            label16.Location = new Point(448, 107);
            label16.Name = "label16";
            label16.Size = new Size(75, 21);
            label16.TabIndex = 34;
            label16.Text = "Publisher";
            // 
            // Bauthor
            // 
            Bauthor.Location = new Point(293, 131);
            Bauthor.Name = "Bauthor";
            Bauthor.Size = new Size(135, 23);
            Bauthor.TabIndex = 32;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(5, 315);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(874, 225);
            dataGridView1.TabIndex = 31;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.ForestGreen;
            label14.Location = new Point(335, 281);
            label14.Name = "label14";
            label14.Size = new Size(77, 21);
            label14.TabIndex = 28;
            label14.Text = "Book List";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 12F);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(757, 107);
            label12.Name = "label12";
            label12.Size = new Size(44, 21);
            label12.TabIndex = 27;
            label12.Text = "Price";
            label12.Click += label12_Click;
            // 
            // resetbtn
            // 
            resetbtn.BackColor = Color.LimeGreen;
            resetbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            resetbtn.ForeColor = Color.White;
            resetbtn.Location = new Point(580, 207);
            resetbtn.Name = "resetbtn";
            resetbtn.Size = new Size(114, 39);
            resetbtn.TabIndex = 24;
            resetbtn.Text = "Reset";
            resetbtn.UseVisualStyleBackColor = false;
            resetbtn.Click += resetbtn_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(604, 107);
            label5.Name = "label5";
            label5.Size = new Size(70, 21);
            label5.TabIndex = 26;
            label5.Text = "Quantity";
            label5.Click += label5_Click_1;
            // 
            // createbtn
            // 
            createbtn.BackColor = Color.LimeGreen;
            createbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            createbtn.ForeColor = Color.White;
            createbtn.Location = new Point(449, 207);
            createbtn.Name = "createbtn";
            createbtn.Size = new Size(114, 39);
            createbtn.TabIndex = 23;
            createbtn.Text = "Create";
            createbtn.UseVisualStyleBackColor = false;
            // 
            // pricetb
            // 
            pricetb.Location = new Point(757, 131);
            pricetb.Name = "pricetb";
            pricetb.Size = new Size(97, 23);
            pricetb.TabIndex = 25;
            // 
            // editbtn
            // 
            editbtn.BackColor = Color.LimeGreen;
            editbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            editbtn.ForeColor = Color.White;
            editbtn.Location = new Point(312, 207);
            editbtn.Name = "editbtn";
            editbtn.Size = new Size(114, 39);
            editbtn.TabIndex = 22;
            editbtn.Text = "Edit";
            editbtn.UseVisualStyleBackColor = false;
            editbtn.Click += editbtn_Click;
            // 
            // qtytab
            // 
            qtytab.Location = new Point(604, 131);
            qtytab.Name = "qtytab";
            qtytab.Size = new Size(134, 23);
            qtytab.TabIndex = 24;
            // 
            // savebtn
            // 
            savebtn.BackColor = Color.LimeGreen;
            savebtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            savebtn.ForeColor = Color.White;
            savebtn.Location = new Point(172, 207);
            savebtn.Name = "savebtn";
            savebtn.Size = new Size(114, 39);
            savebtn.TabIndex = 21;
            savebtn.Text = "Save";
            savebtn.UseVisualStyleBackColor = false;
            savebtn.Click += savebtn_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(293, 107);
            label6.Name = "label6";
            label6.Size = new Size(58, 21);
            label6.TabIndex = 22;
            label6.Text = "Author";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Algerian", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(318, 10);
            label9.Name = "label9";
            label9.Size = new Size(100, 21);
            label9.TabIndex = 13;
            label9.Text = "Book Hub";
            // 
            // Btitle
            // 
            Btitle.Location = new Point(127, 131);
            Btitle.Name = "Btitle";
            Btitle.Size = new Size(148, 23);
            Btitle.TabIndex = 21;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(348, 34);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(53, 59);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(127, 107);
            label7.Name = "label7";
            label7.Size = new Size(78, 21);
            label7.TabIndex = 19;
            label7.Text = "Book Title";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 12F);
            label13.ForeColor = Color.Black;
            label13.Location = new Point(31, 107);
            label13.Name = "label13";
            label13.Size = new Size(64, 21);
            label13.TabIndex = 18;
            label13.Text = "Book ID";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaptionText;
            panel1.Controls.Add(pictureBox5);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(pictureBox3);
            panel1.Location = new Point(0, 30);
            panel1.Name = "panel1";
            panel1.Size = new Size(230, 568);
            panel1.TabIndex = 4;
            panel1.Paint += panel1_Paint;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(-48, 3);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(326, 171);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 2;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(5, 172);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(220, 163);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 1;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(-21, 318);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(342, 234);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 0;
            pictureBox3.TabStop = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.DarkCyan;
            panel3.Controls.Add(label1);
            panel3.Controls.Add(label17);
            panel3.Controls.Add(label18);
            panel3.Controls.Add(label19);
            panel3.Controls.Add(label20);
            panel3.Controls.Add(label21);
            panel3.Controls.Add(label22);
            panel3.Controls.Add(label23);
            panel3.Controls.Add(label24);
            panel3.Controls.Add(label25);
            panel3.Controls.Add(label26);
            panel3.Controls.Add(pictureBox2);
            panel3.Location = new Point(0, 1);
            panel3.Name = "panel3";
            panel3.Size = new Size(1113, 36);
            panel3.TabIndex = 6;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.BackColor = Color.DarkCyan;
            label17.Font = new Font("Algerian", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.ForeColor = Color.White;
            label17.Location = new Point(992, 8);
            label17.Name = "label17";
            label17.Size = new Size(58, 18);
            label17.TabIndex = 11;
            label17.Text = "Login";
            label17.Click += label17_Click;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.BackColor = Color.DarkCyan;
            label18.Font = new Font("Algerian", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.ForeColor = Color.White;
            label18.Location = new Point(637, 8);
            label18.Name = "label18";
            label18.Size = new Size(121, 18);
            label18.TabIndex = 10;
            label18.Text = "Bill Details";
            label18.Click += label18_Click;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.BackColor = Color.DarkCyan;
            label19.Font = new Font("Algerian", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label19.ForeColor = Color.White;
            label19.Location = new Point(544, 8);
            label19.Name = "label19";
            label19.Size = new Size(87, 18);
            label19.TabIndex = 9;
            label19.Text = "Payment";
            label19.Click += label19_Click;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.BackColor = Color.DarkCyan;
            label20.Font = new Font("Algerian", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label20.ForeColor = Color.White;
            label20.Location = new Point(432, 8);
            label20.Name = "label20";
            label20.Size = new Size(105, 18);
            label20.TabIndex = 8;
            label20.Text = "Customers";
            label20.Click += label20_Click;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.BackColor = Color.DarkCyan;
            label21.Font = new Font("Algerian", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label21.ForeColor = Color.White;
            label21.Location = new Point(365, 8);
            label21.Name = "label21";
            label21.Size = new Size(61, 18);
            label21.TabIndex = 7;
            label21.Text = "Staff";
            label21.Click += label21_Click;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.BackColor = Color.DarkCyan;
            label22.Font = new Font("Algerian", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label22.ForeColor = Color.White;
            label22.Location = new Point(411, 20);
            label22.Name = "label22";
            label22.Size = new Size(0, 21);
            label22.TabIndex = 6;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.BackColor = Color.DarkCyan;
            label23.Font = new Font("Algerian", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label23.ForeColor = Color.White;
            label23.Location = new Point(262, 8);
            label23.Name = "label23";
            label23.Size = new Size(97, 18);
            label23.TabIndex = 5;
            label23.Text = "Suppliers";
            label23.Click += label23_Click;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.BackColor = Color.ForestGreen;
            label24.Font = new Font("Algerian", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label24.ForeColor = Color.White;
            label24.Location = new Point(135, 8);
            label24.Name = "label24";
            label24.Size = new Size(121, 18);
            label24.TabIndex = 4;
            label24.Text = "Books Stock";
            label24.Click += label24_Click;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.BackColor = Color.DarkCyan;
            label25.Font = new Font("Algerian", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label25.ForeColor = Color.White;
            label25.Location = new Point(75, 8);
            label25.Name = "label25";
            label25.Size = new Size(54, 18);
            label25.TabIndex = 3;
            label25.Text = "Home";
            label25.Click += label25_Click;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.BackColor = Color.DarkCyan;
            label26.Font = new Font("Algerian", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.ForeColor = Color.White;
            label26.Location = new Point(1081, 0);
            label26.Name = "label26";
            label26.Size = new Size(24, 21);
            label26.TabIndex = 2;
            label26.Text = "X";
            label26.Click += label26_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(0, -17);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(69, 58);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.DarkCyan;
            label1.Font = new Font("Algerian", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(764, 8);
            label1.Name = "label1";
            label1.Size = new Size(62, 18);
            label1.TabIndex = 13;
            label1.Text = "SALES";
            label1.Click += label1_Click_1;
            // 
            // Books
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PeachPuff;
            ClientSize = new Size(1106, 584);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Books";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Books";
            Load += Books_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private PictureBox pictureBox1;
        private Panel panel1;
        private Label label9;
        private Button resetbtn;
        private Button createbtn;
        private Button editbtn;
        private Button savebtn;
        private DataGridView dataGridView1;
        private Label label14;
        private Label label12;
        private Label label5;
        private TextBox pricetb;
        private TextBox qtytab;
        private Label label6;
        private TextBox Btitle;
        private Label label7;
        private Label label13;
        private TextBox Bauthor;
        private TextBox Bpublisher;
        private Label label16;
        private ComboBox combobook;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private Panel panel3;
        private Label label17;
        private Label label18;
        private Label label19;
        private Label label20;
        private Label label21;
        private Label label22;
        private Label label23;
        private Label label24;
        private Label label25;
        private Label label26;
        private PictureBox pictureBox2;
        private Label label1;
    }
}
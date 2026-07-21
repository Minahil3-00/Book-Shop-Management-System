namespace Bookshop
{
    partial class Staff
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Staff));
            pictureBox1 = new PictureBox();
            label9 = new Label();
            panel2 = new Panel();
            dataGridView1 = new DataGridView();
            comboboxid = new ComboBox();
            label1 = new Label();
            srole = new TextBox();
            label12 = new Label();
            label5 = new Label();
            saddres = new TextBox();
            resetbtn = new Button();
            scontact = new TextBox();
            createbtn = new Button();
            sname = new TextBox();
            editbtn = new Button();
            label6 = new Label();
            savebtn = new Button();
            label7 = new Label();
            panel1 = new Panel();
            pictureBox4 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox3 = new PictureBox();
            panel3 = new Panel();
            label14 = new Label();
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
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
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
            // panel2
            // 
            panel2.BackColor = Color.PeachPuff;
            panel2.Controls.Add(dataGridView1);
            panel2.Controls.Add(comboboxid);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(srole);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(saddres);
            panel2.Controls.Add(resetbtn);
            panel2.Controls.Add(scontact);
            panel2.Controls.Add(createbtn);
            panel2.Controls.Add(sname);
            panel2.Controls.Add(editbtn);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(savebtn);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(218, 24);
            panel2.Name = "panel2";
            panel2.Size = new Size(891, 560);
            panel2.TabIndex = 9;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 272);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(888, 285);
            dataGridView1.TabIndex = 48;
            // 
            // comboboxid
            // 
            comboboxid.FormattingEnabled = true;
            comboboxid.Location = new Point(21, 145);
            comboboxid.Name = "comboboxid";
            comboboxid.Size = new Size(121, 23);
            comboboxid.TabIndex = 47;
            comboboxid.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(507, 116);
            label1.Name = "label1";
            label1.Size = new Size(41, 21);
            label1.TabIndex = 46;
            label1.Text = "Role";
            // 
            // srole
            // 
            srole.Location = new Point(507, 140);
            srole.Name = "srole";
            srole.Size = new Size(158, 23);
            srole.TabIndex = 45;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 12F);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(680, 116);
            label12.Name = "label12";
            label12.Size = new Size(66, 21);
            label12.TabIndex = 44;
            label12.Text = "Address";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(338, 121);
            label5.Name = "label5";
            label5.Size = new Size(63, 21);
            label5.TabIndex = 43;
            label5.Text = "Contact";
            // 
            // saddres
            // 
            saddres.Location = new Point(680, 140);
            saddres.Name = "saddres";
            saddres.Size = new Size(185, 23);
            saddres.TabIndex = 42;
            // 
            // resetbtn
            // 
            resetbtn.BackColor = Color.LimeGreen;
            resetbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            resetbtn.ForeColor = Color.White;
            resetbtn.Location = new Point(567, 191);
            resetbtn.Name = "resetbtn";
            resetbtn.Size = new Size(114, 39);
            resetbtn.TabIndex = 24;
            resetbtn.Text = "Reset";
            resetbtn.UseVisualStyleBackColor = false;
            resetbtn.Click += resetbtn_Click;
            // 
            // scontact
            // 
            scontact.Location = new Point(338, 145);
            scontact.Name = "scontact";
            scontact.Size = new Size(152, 23);
            scontact.TabIndex = 41;
            // 
            // createbtn
            // 
            createbtn.BackColor = Color.LimeGreen;
            createbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            createbtn.ForeColor = Color.White;
            createbtn.Location = new Point(436, 191);
            createbtn.Name = "createbtn";
            createbtn.Size = new Size(114, 39);
            createbtn.TabIndex = 23;
            createbtn.Text = "Create";
            createbtn.UseVisualStyleBackColor = false;
            // 
            // sname
            // 
            sname.Location = new Point(159, 145);
            sname.Name = "sname";
            sname.Size = new Size(164, 23);
            sname.TabIndex = 40;
            // 
            // editbtn
            // 
            editbtn.BackColor = Color.LimeGreen;
            editbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            editbtn.ForeColor = Color.White;
            editbtn.Location = new Point(299, 191);
            editbtn.Name = "editbtn";
            editbtn.Size = new Size(114, 39);
            editbtn.TabIndex = 22;
            editbtn.Text = "Edit";
            editbtn.UseVisualStyleBackColor = false;
            editbtn.Click += editbtn_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(159, 116);
            label6.Name = "label6";
            label6.Size = new Size(89, 21);
            label6.TabIndex = 38;
            label6.Text = "Staff-Name";
            // 
            // savebtn
            // 
            savebtn.BackColor = Color.LimeGreen;
            savebtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            savebtn.ForeColor = Color.White;
            savebtn.Location = new Point(159, 191);
            savebtn.Name = "savebtn";
            savebtn.Size = new Size(114, 39);
            savebtn.TabIndex = 21;
            savebtn.Text = "Save";
            savebtn.UseVisualStyleBackColor = false;
            savebtn.Click += savebtn_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(13, 116);
            label7.Name = "label7";
            label7.Size = new Size(60, 21);
            label7.TabIndex = 37;
            label7.Text = "Staff-id";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaptionText;
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(pictureBox6);
            panel1.Controls.Add(pictureBox3);
            panel1.Location = new Point(4, 34);
            panel1.Name = "panel1";
            panel1.Size = new Size(218, 550);
            panel1.TabIndex = 8;
            panel1.Paint += panel1_Paint;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(0, 218);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(218, 169);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 1;
            pictureBox4.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(0, 3);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(269, 217);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 3;
            pictureBox6.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(3, 383);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(212, 170);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 0;
            pictureBox3.TabStop = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.DarkCyan;
            panel3.Controls.Add(label14);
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
            panel3.Location = new Point(4, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(1113, 36);
            panel3.TabIndex = 10;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.DarkCyan;
            label14.Font = new Font("Algerian", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.White;
            label14.Location = new Point(764, 8);
            label14.Name = "label14";
            label14.Size = new Size(62, 18);
            label14.TabIndex = 13;
            label14.Text = "SALES";
            label14.Click += label14_Click;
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
            label21.BackColor = Color.ForestGreen;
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
            label24.BackColor = Color.DarkCyan;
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
            // Staff
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PeachPuff;
            ClientSize = new Size(1106, 584);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Staff";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Staff";
            Load += Staff_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private PictureBox pictureBox1;
        private Label label9;
        private Panel panel2;
        private Button resetbtn;
        private Button createbtn;
        private Button editbtn;
        private Button savebtn;
        private Panel panel1;
        private Label label12;
        private Label label5;
        private TextBox saddres;
        private TextBox scontact;
        private TextBox sname;
        private Label label6;
        private Label label7;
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
        private PictureBox pictureBox4;
        private PictureBox pictureBox6;
        private ComboBox comboboxid;
        private Label label1;
        private TextBox srole;
        private DataGridView dataGridView1;
        private Label label14;
    }
}
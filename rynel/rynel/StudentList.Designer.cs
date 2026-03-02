namespace rynel
{
    partial class StudentList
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
            label1 = new Label();
            txtmasterlist = new TextBox();
            btnsearch = new Button();
            dataGridView1 = new DataGridView();
            btnreffresh = new Button();
            lblupdatestudent = new Label();
            lblid = new Label();
            lblfirstname = new Label();
            label5 = new Label();
            lblcourse = new Label();
            lblsection = new Label();
            lblage = new Label();
            btnsaverecord = new Button();
            btndelete = new Button();
            textBox2 = new TextBox();
            lbllastname = new TextBox();
            textBox4 = new TextBox();
            cbsection = new ComboBox();
            comboBox1 = new ComboBox();
            txtage = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(58, 59);
            label1.Name = "label1";
            label1.Size = new Size(111, 15);
            label1.TabIndex = 0;
            label1.Text = "student master list";
            // 
            // txtmasterlist
            // 
            txtmasterlist.Location = new Point(58, 77);
            txtmasterlist.Name = "txtmasterlist";
            txtmasterlist.Size = new Size(158, 23);
            txtmasterlist.TabIndex = 1;
            // 
            // btnsearch
            // 
            btnsearch.BackColor = Color.Chartreuse;
            btnsearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnsearch.Location = new Point(235, 77);
            btnsearch.Name = "btnsearch";
            btnsearch.Size = new Size(75, 23);
            btnsearch.TabIndex = 2;
            btnsearch.Text = "search";
            btnsearch.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(37, 125);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(377, 299);
            dataGridView1.TabIndex = 3;
            // 
            // btnreffresh
            // 
            btnreffresh.BackColor = Color.Lime;
            btnreffresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnreffresh.Location = new Point(373, 33);
            btnreffresh.Name = "btnreffresh";
            btnreffresh.Size = new Size(75, 23);
            btnreffresh.TabIndex = 4;
            btnreffresh.Text = "Reffresh";
            btnreffresh.UseVisualStyleBackColor = false;
            // 
            // lblupdatestudent
            // 
            lblupdatestudent.AutoSize = true;
            lblupdatestudent.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblupdatestudent.Location = new Point(517, 37);
            lblupdatestudent.Name = "lblupdatestudent";
            lblupdatestudent.Size = new Size(163, 15);
            lblupdatestudent.TabIndex = 5;
            lblupdatestudent.Text = "Update student information";
            // 
            // lblid
            // 
            lblid.AutoSize = true;
            lblid.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblid.Location = new Point(478, 85);
            lblid.Name = "lblid";
            lblid.Size = new Size(23, 15);
            lblid.TabIndex = 6;
            lblid.Text = "ID:";
            // 
            // lblfirstname
            // 
            lblfirstname.AutoSize = true;
            lblfirstname.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblfirstname.Location = new Point(441, 110);
            lblfirstname.Name = "lblfirstname";
            lblfirstname.Size = new Size(68, 15);
            lblfirstname.TabIndex = 7;
            lblfirstname.Text = "First name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(443, 143);
            label5.Name = "label5";
            label5.Size = new Size(66, 15);
            label5.TabIndex = 8;
            label5.Text = "Last name:";
            // 
            // lblcourse
            // 
            lblcourse.AutoSize = true;
            lblcourse.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblcourse.Location = new Point(461, 175);
            lblcourse.Name = "lblcourse";
            lblcourse.Size = new Size(48, 15);
            lblcourse.TabIndex = 9;
            lblcourse.Text = "Course:";
            // 
            // lblsection
            // 
            lblsection.AutoSize = true;
            lblsection.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblsection.Location = new Point(457, 212);
            lblsection.Name = "lblsection";
            lblsection.Size = new Size(52, 15);
            lblsection.TabIndex = 10;
            lblsection.Text = "Section:";
            // 
            // lblage
            // 
            lblage.AutoSize = true;
            lblage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblage.Location = new Point(478, 250);
            lblage.Name = "lblage";
            lblage.Size = new Size(32, 15);
            lblage.TabIndex = 11;
            lblage.Text = "Age:";
            // 
            // btnsaverecord
            // 
            btnsaverecord.BackColor = Color.Lime;
            btnsaverecord.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnsaverecord.Location = new Point(535, 276);
            btnsaverecord.Name = "btnsaverecord";
            btnsaverecord.Size = new Size(102, 42);
            btnsaverecord.TabIndex = 12;
            btnsaverecord.Text = "SAVE RECORD";
            btnsaverecord.UseVisualStyleBackColor = false;
            // 
            // btndelete
            // 
            btndelete.BackColor = Color.Red;
            btndelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btndelete.Location = new Point(535, 324);
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(102, 41);
            btndelete.TabIndex = 13;
            btndelete.Text = "DELETE RECORD";
            btndelete.UseVisualStyleBackColor = false;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(515, 78);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(158, 23);
            textBox2.TabIndex = 14;
            // 
            // lbllastname
            // 
            lbllastname.Location = new Point(517, 139);
            lbllastname.Name = "lbllastname";
            lbllastname.Size = new Size(158, 23);
            lbllastname.TabIndex = 15;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(515, 110);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(158, 23);
            textBox4.TabIndex = 16;
            // 
            // cbsection
            // 
            cbsection.FormattingEnabled = true;
            cbsection.Items.AddRange(new object[] { "A", "B", "C", "D" });
            cbsection.Location = new Point(515, 204);
            cbsection.Name = "cbsection";
            cbsection.Size = new Size(164, 23);
            cbsection.TabIndex = 17;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "ACT", "BSOA", "HM" });
            comboBox1.Location = new Point(515, 172);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(164, 23);
            comboBox1.TabIndex = 18;
            // 
            // txtage
            // 
            txtage.Location = new Point(517, 247);
            txtage.Name = "txtage";
            txtage.Size = new Size(164, 23);
            txtage.TabIndex = 19;
            // 
            // StudentList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtage);
            Controls.Add(comboBox1);
            Controls.Add(cbsection);
            Controls.Add(textBox4);
            Controls.Add(lbllastname);
            Controls.Add(textBox2);
            Controls.Add(btndelete);
            Controls.Add(btnsaverecord);
            Controls.Add(lblage);
            Controls.Add(lblsection);
            Controls.Add(lblcourse);
            Controls.Add(label5);
            Controls.Add(lblfirstname);
            Controls.Add(lblid);
            Controls.Add(lblupdatestudent);
            Controls.Add(btnreffresh);
            Controls.Add(dataGridView1);
            Controls.Add(btnsearch);
            Controls.Add(txtmasterlist);
            Controls.Add(label1);
            Name = "StudentList";
            Text = "StudentList";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtmasterlist;
        private Button btnsearch;
        private DataGridView dataGridView1;
        private Button btnreffresh;
        private Label lblupdatestudent;
        private Label lblid;
        private Label lblfirstname;
        private Label label5;
        private Label lblcourse;
        private Label lblsection;
        private Label lblage;
        private Button btnsaverecord;
        private Button btndelete;
        private TextBox textBox2;
        private TextBox lbllastname;
        private TextBox textBox4;
        private ComboBox cbsection;
        private ComboBox comboBox1;
        private TextBox txtage;
    }
}
namespace rynel
{
    partial class RegisterStudent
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
            lblrsi = new Label();
            lblfirstname = new Label();
            lblsection = new Label();
            lblcourse = new Label();
            lbllastname = new Label();
            lblage = new Label();
            txtfirstname = new TextBox();
            txtlastname = new TextBox();
            cbcourse = new ComboBox();
            cbsection = new ComboBox();
            txtage = new TextBox();
            SuspendLayout();
            // 
            // lblrsi
            // 
            lblrsi.AutoSize = true;
            lblrsi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblrsi.Location = new Point(258, 91);
            lblrsi.Name = "lblrsi";
            lblrsi.Size = new Size(205, 15);
            lblrsi.TabIndex = 0;
            lblrsi.Text = "REGISTER STUDENT INFORMATION";
            // 
            // lblfirstname
            // 
            lblfirstname.AutoSize = true;
            lblfirstname.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblfirstname.Location = new Point(136, 135);
            lblfirstname.Name = "lblfirstname";
            lblfirstname.Size = new Size(64, 15);
            lblfirstname.TabIndex = 1;
            lblfirstname.Text = "firstname:";
            // 
            // lblsection
            // 
            lblsection.AutoSize = true;
            lblsection.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblsection.Location = new Point(135, 247);
            lblsection.Name = "lblsection";
            lblsection.Size = new Size(50, 15);
            lblsection.TabIndex = 2;
            lblsection.Text = "section:";
            // 
            // lblcourse
            // 
            lblcourse.AutoSize = true;
            lblcourse.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblcourse.Location = new Point(136, 208);
            lblcourse.Name = "lblcourse";
            lblcourse.Size = new Size(48, 15);
            lblcourse.TabIndex = 3;
            lblcourse.Text = "Course:";
            // 
            // lbllastname
            // 
            lbllastname.AutoSize = true;
            lbllastname.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbllastname.Location = new Point(136, 174);
            lbllastname.Name = "lbllastname";
            lbllastname.Size = new Size(63, 15);
            lbllastname.TabIndex = 4;
            lbllastname.Text = "last name:";
            // 
            // lblage
            // 
            lblage.AutoSize = true;
            lblage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblage.Location = new Point(135, 287);
            lblage.Name = "lblage";
            lblage.Size = new Size(32, 15);
            lblage.TabIndex = 5;
            lblage.Text = "Age:";
            // 
            // txtfirstname
            // 
            txtfirstname.Location = new Point(258, 127);
            txtfirstname.Name = "txtfirstname";
            txtfirstname.Size = new Size(164, 23);
            txtfirstname.TabIndex = 6;
            // 
            // txtlastname
            // 
            txtlastname.Location = new Point(258, 171);
            txtlastname.Name = "txtlastname";
            txtlastname.Size = new Size(164, 23);
            txtlastname.TabIndex = 7;
            // 
            // cbcourse
            // 
            cbcourse.FormattingEnabled = true;
            cbcourse.Items.AddRange(new object[] { "ACT", "BSOA", "HM" });
            cbcourse.Location = new Point(258, 212);
            cbcourse.Name = "cbcourse";
            cbcourse.Size = new Size(164, 23);
            cbcourse.TabIndex = 8;
            cbcourse.SelectedIndexChanged += cbcourse_SelectedIndexChanged;
            // 
            // cbsection
            // 
            cbsection.FormattingEnabled = true;
            cbsection.Items.AddRange(new object[] { "A", "B", "C", "D" });
            cbsection.Location = new Point(258, 247);
            cbsection.Name = "cbsection";
            cbsection.Size = new Size(164, 23);
            cbsection.TabIndex = 9;
            // 
            // txtage
            // 
            txtage.Location = new Point(258, 287);
            txtage.Name = "txtage";
            txtage.Size = new Size(164, 23);
            txtage.TabIndex = 10;
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtage);
            Controls.Add(cbsection);
            Controls.Add(cbcourse);
            Controls.Add(txtlastname);
            Controls.Add(txtfirstname);
            Controls.Add(lblage);
            Controls.Add(lbllastname);
            Controls.Add(lblcourse);
            Controls.Add(lblsection);
            Controls.Add(lblfirstname);
            Controls.Add(lblrsi);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblrsi;
        private Label lblfirstname;
        private Label lblsection;
        private Label lblcourse;
        private Label lbllastname;
        private Label lblage;
        private TextBox txtfirstname;
        private TextBox txtlastname;
        private ComboBox cbcourse;
        private ComboBox cbsection;
        private TextBox txtage;
    }
}
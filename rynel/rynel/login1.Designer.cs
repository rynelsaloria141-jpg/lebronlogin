namespace rynel
{
    partial class login1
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
            lbluser = new Label();
            lblpass = new Label();
            txtusername = new TextBox();
            txtpassword = new TextBox();
            btnlogin = new Button();
            SuspendLayout();
            // 
            // lbluser
            // 
            lbluser.AutoSize = true;
            lbluser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbluser.Location = new Point(154, 135);
            lbluser.Name = "lbluser";
            lbluser.Size = new Size(69, 15);
            lbluser.TabIndex = 0;
            lbluser.Text = "UserName:";
            // 
            // lblpass
            // 
            lblpass.AutoSize = true;
            lblpass.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblpass.Location = new Point(154, 177);
            lblpass.Name = "lblpass";
            lblpass.Size = new Size(71, 15);
            lblpass.TabIndex = 1;
            lblpass.Text = "PassWORD:";
            // 
            // txtusername
            // 
            txtusername.Location = new Point(245, 127);
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(176, 23);
            txtusername.TabIndex = 2;
            // 
            // txtpassword
            // 
            txtpassword.Location = new Point(245, 174);
            txtpassword.Name = "txtpassword";
            txtpassword.Size = new Size(176, 23);
            txtpassword.TabIndex = 3;
            // 
            // btnlogin
            // 
            btnlogin.BackColor = Color.Lime;
            btnlogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnlogin.Location = new Point(269, 216);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(124, 36);
            btnlogin.TabIndex = 4;
            btnlogin.Text = "Login";
            btnlogin.UseVisualStyleBackColor = false;
            btnlogin.Click += btnlogin_Click;
            // 
            // login1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(597, 374);
            Controls.Add(btnlogin);
            Controls.Add(txtpassword);
            Controls.Add(txtusername);
            Controls.Add(lblpass);
            Controls.Add(lbluser);
            Name = "login1";
            Text = "login1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbluser;
        private Label lblpass;
        private TextBox txtusername;
        private TextBox txtpassword;
        private Button btnlogin;
    }
}
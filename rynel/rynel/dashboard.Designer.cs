namespace rynel
{
    partial class dashboard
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
            btnRS = new Button();
            btnSL = new Button();
            SuspendLayout();
            // 
            // btnRS
            // 
            btnRS.BackColor = Color.Lime;
            btnRS.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRS.Location = new Point(116, 169);
            btnRS.Name = "btnRS";
            btnRS.Size = new Size(201, 78);
            btnRS.TabIndex = 0;
            btnRS.Text = "RegisterStudent";
            btnRS.UseVisualStyleBackColor = false;
            // 
            // btnSL
            // 
            btnSL.BackColor = Color.Red;
            btnSL.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSL.ForeColor = Color.Black;
            btnSL.Location = new Point(387, 169);
            btnSL.Name = "btnSL";
            btnSL.Size = new Size(201, 78);
            btnSL.TabIndex = 1;
            btnSL.Text = "StudentList";
            btnSL.UseVisualStyleBackColor = false;
            // 
            // dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 192);
            ClientSize = new Size(697, 302);
            Controls.Add(btnSL);
            Controls.Add(btnRS);
            Name = "dashboard";
            Text = "dashboard";
            ResumeLayout(false);
        }

        #endregion

        private Button btnRS;
        private Button btnSL;
    }
}
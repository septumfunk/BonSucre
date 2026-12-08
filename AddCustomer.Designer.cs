namespace BonSucre
{
    partial class AddCustomer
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
            custGroup = new GroupBox();
            dobYear = new TextBox();
            dobDay = new TextBox();
            dobMonth = new TextBox();
            dobLabel = new Label();
            emailBox = new TextBox();
            emailLabel = new Label();
            nameBox = new TextBox();
            nameLabel = new Label();
            custSubmit = new Button();
            custGroup.SuspendLayout();
            SuspendLayout();
            // 
            // custGroup
            // 
            custGroup.Controls.Add(dobYear);
            custGroup.Controls.Add(dobDay);
            custGroup.Controls.Add(dobMonth);
            custGroup.Controls.Add(dobLabel);
            custGroup.Controls.Add(emailBox);
            custGroup.Controls.Add(emailLabel);
            custGroup.Controls.Add(nameBox);
            custGroup.Controls.Add(nameLabel);
            custGroup.Location = new Point(12, 12);
            custGroup.Name = "custGroup";
            custGroup.Size = new Size(488, 285);
            custGroup.TabIndex = 0;
            custGroup.TabStop = false;
            custGroup.Text = "Customer Info";
            // 
            // dobYear
            // 
            dobYear.Location = new Point(372, 200);
            dobYear.MaxLength = 4;
            dobYear.Name = "dobYear";
            dobYear.Size = new Size(91, 39);
            dobYear.TabIndex = 7;
            // 
            // dobDay
            // 
            dobDay.Location = new Point(322, 200);
            dobDay.MaxLength = 2;
            dobDay.Name = "dobDay";
            dobDay.Size = new Size(44, 39);
            dobDay.TabIndex = 6;
            // 
            // dobMonth
            // 
            dobMonth.Location = new Point(271, 200);
            dobMonth.MaxLength = 2;
            dobMonth.Name = "dobMonth";
            dobMonth.Size = new Size(45, 39);
            dobMonth.TabIndex = 5;
            // 
            // dobLabel
            // 
            dobLabel.AutoSize = true;
            dobLabel.Location = new Point(16, 203);
            dobLabel.Name = "dobLabel";
            dobLabel.Size = new Size(193, 32);
            dobLabel.TabIndex = 4;
            dobLabel.Text = "DOB (M/D/YYYY)";
            dobLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // emailBox
            // 
            emailBox.Location = new Point(183, 129);
            emailBox.MaxLength = 100;
            emailBox.Name = "emailBox";
            emailBox.Size = new Size(280, 39);
            emailBox.TabIndex = 3;
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.Location = new Point(52, 132);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(71, 32);
            emailLabel.TabIndex = 2;
            emailLabel.Text = "Email";
            emailLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // nameBox
            // 
            nameBox.Location = new Point(183, 60);
            nameBox.MaxLength = 100;
            nameBox.Name = "nameBox";
            nameBox.Size = new Size(280, 39);
            nameBox.TabIndex = 1;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(45, 63);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(78, 32);
            nameLabel.TabIndex = 0;
            nameLabel.Text = "Name";
            nameLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // custSubmit
            // 
            custSubmit.Location = new Point(128, 313);
            custSubmit.Name = "custSubmit";
            custSubmit.Size = new Size(254, 67);
            custSubmit.TabIndex = 0;
            custSubmit.Text = "Submit";
            custSubmit.UseVisualStyleBackColor = true;
            custSubmit.Click += custSubmit_Click;
            // 
            // AddCustomer
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(512, 399);
            Controls.Add(custSubmit);
            Controls.Add(custGroup);
            Name = "AddCustomer";
            Text = "Add Customer";
            custGroup.ResumeLayout(false);
            custGroup.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox custGroup;
        private Button custSubmit;
        private TextBox nameBox;
        private Label nameLabel;
        private TextBox emailBox;
        private Label emailLabel;
        private TextBox dobMonth;
        private Label dobLabel;
        private TextBox dobYear;
        private TextBox dobDay;
    }
}
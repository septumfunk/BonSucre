namespace BonSucre
{
    partial class AddDessert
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
            dessertGroup = new GroupBox();
            categBox = new TextBox();
            categLabel = new Label();
            priceBox = new TextBox();
            priceLabel = new Label();
            nameBox = new TextBox();
            nameLabel = new Label();
            dessertSubmit = new Button();
            deleteButton = new Button();
            existingEntry = new ComboBox();
            existingLabel = new Label();
            dessertGroup.SuspendLayout();
            SuspendLayout();
            // 
            // dessertGroup
            // 
            dessertGroup.Controls.Add(categBox);
            dessertGroup.Controls.Add(categLabel);
            dessertGroup.Controls.Add(priceBox);
            dessertGroup.Controls.Add(priceLabel);
            dessertGroup.Controls.Add(nameBox);
            dessertGroup.Controls.Add(nameLabel);
            dessertGroup.Location = new Point(12, 64);
            dessertGroup.Name = "dessertGroup";
            dessertGroup.Size = new Size(484, 285);
            dessertGroup.TabIndex = 0;
            dessertGroup.TabStop = false;
            dessertGroup.Text = "Dessert Info";
            // 
            // categBox
            // 
            categBox.Location = new Point(251, 200);
            categBox.MaxLength = 100;
            categBox.Name = "categBox";
            categBox.Size = new Size(205, 39);
            categBox.TabIndex = 5;
            // 
            // categLabel
            // 
            categLabel.AutoSize = true;
            categLabel.Location = new Point(31, 203);
            categLabel.Name = "categLabel";
            categLabel.Size = new Size(110, 32);
            categLabel.TabIndex = 4;
            categLabel.Text = "Category";
            categLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // priceBox
            // 
            priceBox.Location = new Point(342, 129);
            priceBox.MaxLength = 16;
            priceBox.Name = "priceBox";
            priceBox.Size = new Size(114, 39);
            priceBox.TabIndex = 3;
            // 
            // priceLabel
            // 
            priceLabel.AutoSize = true;
            priceLabel.Location = new Point(70, 132);
            priceLabel.Name = "priceLabel";
            priceLabel.Size = new Size(65, 32);
            priceLabel.TabIndex = 2;
            priceLabel.Text = "Price";
            priceLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // nameBox
            // 
            nameBox.Location = new Point(169, 60);
            nameBox.MaxLength = 100;
            nameBox.Name = "nameBox";
            nameBox.Size = new Size(287, 39);
            nameBox.TabIndex = 1;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(63, 63);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(78, 32);
            nameLabel.TabIndex = 0;
            nameLabel.Text = "Name";
            nameLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dessertSubmit
            // 
            dessertSubmit.Location = new Point(12, 366);
            dessertSubmit.Name = "dessertSubmit";
            dessertSubmit.Size = new Size(230, 67);
            dessertSubmit.TabIndex = 0;
            dessertSubmit.Text = "Submit";
            dessertSubmit.UseVisualStyleBackColor = true;
            dessertSubmit.Click += dessertSubmit_Click;
            // 
            // existingEntry
            // 
            existingEntry.DropDownStyle = ComboBoxStyle.DropDownList;
            existingEntry.FormattingEnabled = true;
            existingEntry.Location = new Point(181, 18);
            existingEntry.Name = "existingEntry";
            existingEntry.Size = new Size(287, 40);
            existingEntry.TabIndex = 1;
            existingEntry.SelectedIndexChanged += existingEntry_SelectedIndexChanged;
            // 
            // existingLabel
            // 
            existingLabel.AutoSize = true;
            existingLabel.Location = new Point(58, 21);
            existingLabel.Name = "existingLabel";
            existingLabel.Size = new Size(95, 32);
            existingLabel.TabIndex = 6;
            existingLabel.Text = "Existing";
            existingLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // deleteButton
            // 
            deleteButton.Location = new Point(250, 366);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(246, 67);
            deleteButton.TabIndex = 9;
            deleteButton.Text = "Delete";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;
            // 
            // AddDessert
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(508, 445);
            Controls.Add(existingLabel);
            Controls.Add(existingEntry);
            Controls.Add(deleteButton);
            Controls.Add(dessertSubmit);
            Controls.Add(dessertGroup);
            Name = "AddDessert";
            Text = "Add Dessert";
            dessertGroup.ResumeLayout(false);
            dessertGroup.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox dessertGroup;
        private Button dessertSubmit;
        private TextBox nameBox;
        private Label nameLabel;
        private TextBox priceBox;
        private Label priceLabel;
        private TextBox categBox;
        private Label categLabel;
        private ComboBox existingEntry;
        private Button deleteButton;
        private Label existingLabel;
    }
}
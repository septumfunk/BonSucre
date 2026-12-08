namespace BonSucre
{
    partial class MainWindow
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            custGroup = new GroupBox();
            addReview = new Button();
            reviewBox = new TextBox();
            reviewLabel = new Label();
            dessertLabel = new Label();
            dessertCombo = new ComboBox();
            custLabel = new Label();
            custCombo = new ComboBox();
            dbGroup = new GroupBox();
            viewReviews = new Button();
            addDessert = new Button();
            addCust = new Button();
            exitButton = new Button();
            custGroup.SuspendLayout();
            dbGroup.SuspendLayout();
            SuspendLayout();
            // 
            // custGroup
            // 
            custGroup.Controls.Add(addReview);
            custGroup.Controls.Add(reviewBox);
            custGroup.Controls.Add(reviewLabel);
            custGroup.Controls.Add(dessertLabel);
            custGroup.Controls.Add(dessertCombo);
            custGroup.Controls.Add(custLabel);
            custGroup.Controls.Add(custCombo);
            custGroup.Location = new Point(12, 12);
            custGroup.Name = "custGroup";
            custGroup.Size = new Size(451, 364);
            custGroup.TabIndex = 0;
            custGroup.TabStop = false;
            custGroup.Text = "Add Review";
            // 
            // addReview
            // 
            addReview.Location = new Point(103, 274);
            addReview.Name = "addReview";
            addReview.Size = new Size(211, 67);
            addReview.TabIndex = 7;
            addReview.Text = "Add Review";
            addReview.UseVisualStyleBackColor = true;
            // 
            // reviewBox
            // 
            reviewBox.Location = new Point(173, 185);
            reviewBox.Name = "reviewBox";
            reviewBox.Size = new Size(251, 39);
            reviewBox.TabIndex = 6;
            // 
            // reviewLabel
            // 
            reviewLabel.AutoSize = true;
            reviewLabel.Location = new Point(4, 188);
            reviewLabel.Name = "reviewLabel";
            reviewLabel.Size = new Size(154, 32);
            reviewLabel.TabIndex = 5;
            reviewLabel.Text = "Review Score";
            reviewLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dessertLabel
            // 
            dessertLabel.AutoSize = true;
            dessertLabel.Location = new Point(65, 122);
            dessertLabel.Name = "dessertLabel";
            dessertLabel.Size = new Size(93, 32);
            dessertLabel.TabIndex = 3;
            dessertLabel.Text = "Dessert";
            dessertLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dessertCombo
            // 
            dessertCombo.FormattingEnabled = true;
            dessertCombo.Location = new Point(173, 119);
            dessertCombo.Name = "dessertCombo";
            dessertCombo.Size = new Size(251, 40);
            dessertCombo.TabIndex = 2;
            // 
            // custLabel
            // 
            custLabel.AutoSize = true;
            custLabel.Location = new Point(41, 60);
            custLabel.Name = "custLabel";
            custLabel.Size = new Size(117, 32);
            custLabel.TabIndex = 1;
            custLabel.Text = "Customer";
            custLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // custCombo
            // 
            custCombo.FormattingEnabled = true;
            custCombo.Location = new Point(173, 57);
            custCombo.Name = "custCombo";
            custCombo.Size = new Size(251, 40);
            custCombo.TabIndex = 0;
            // 
            // dbGroup
            // 
            dbGroup.Controls.Add(viewReviews);
            dbGroup.Controls.Add(addDessert);
            dbGroup.Controls.Add(addCust);
            dbGroup.Location = new Point(479, 12);
            dbGroup.Name = "dbGroup";
            dbGroup.Size = new Size(265, 255);
            dbGroup.TabIndex = 8;
            dbGroup.TabStop = false;
            dbGroup.Text = "Database";
            // 
            // viewReviews
            // 
            viewReviews.Location = new Point(24, 185);
            viewReviews.Name = "viewReviews";
            viewReviews.Size = new Size(219, 39);
            viewReviews.TabIndex = 11;
            viewReviews.Text = "View Reviews";
            viewReviews.UseVisualStyleBackColor = true;
            viewReviews.Click += viewReviews_Click;
            // 
            // addDessert
            // 
            addDessert.Location = new Point(24, 119);
            addDessert.Name = "addDessert";
            addDessert.Size = new Size(219, 40);
            addDessert.TabIndex = 10;
            addDessert.Text = "Add Dessert";
            addDessert.UseVisualStyleBackColor = true;
            addDessert.Click += addDessert_Click;
            // 
            // addCust
            // 
            addCust.Location = new Point(24, 57);
            addCust.Name = "addCust";
            addCust.Size = new Size(219, 40);
            addCust.TabIndex = 9;
            addCust.Text = "Add Customer";
            addCust.UseVisualStyleBackColor = true;
            addCust.Click += addCust_Click;
            // 
            // exitButton
            // 
            exitButton.Location = new Point(503, 286);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(219, 67);
            exitButton.TabIndex = 9;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click;
            // 
            // MainWindow
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(756, 395);
            Controls.Add(exitButton);
            Controls.Add(dbGroup);
            Controls.Add(custGroup);
            Name = "MainWindow";
            Text = "Bon Sucre";
            custGroup.ResumeLayout(false);
            custGroup.PerformLayout();
            dbGroup.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox custGroup;
        private Label custLabel;
        private ComboBox custCombo;
        private Label dessertLabel;
        private ComboBox dessertCombo;
        private Label reviewLabel;
        private TextBox reviewBox;
        private Button addReview;
        private GroupBox dbGroup;
        private Button addCust;
        private Button addDessert;
        private Button viewReviews;
        private Button exitButton;
    }
}

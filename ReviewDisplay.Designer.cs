namespace BonSucre
{
    partial class ReviewDisplay
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dessertLabel = new Label();
            dessertCombo = new ComboBox();
            reviewList = new ListBox();
            detailGroup = new GroupBox();
            customerLabel = new Label();
            dessertInfoLabel = new Label();
            scoreLabel = new Label();
            detailGroup.SuspendLayout();
            SuspendLayout();
            // 
            // dessertLabel
            // 
            dessertLabel.AutoSize = true;
            dessertLabel.Location = new Point(12, 23);
            dessertLabel.Name = "dessertLabel";
            dessertLabel.Size = new Size(93, 32);
            dessertLabel.TabIndex = 0;
            dessertLabel.Text = "Dessert";
            // 
            // dessertCombo
            // 
            dessertCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            dessertCombo.FormattingEnabled = true;
            dessertCombo.Location = new Point(130, 20);
            dessertCombo.Name = "dessertCombo";
            dessertCombo.Size = new Size(458, 40);
            dessertCombo.TabIndex = 1;
            dessertCombo.SelectedIndexChanged += dessertCombo_SelectedIndexChanged;
            // 
            // reviewList
            // 
            reviewList.FormattingEnabled = true;
            reviewList.Location = new Point(12, 80);
            reviewList.Name = "reviewList";
            reviewList.Size = new Size(576, 196);
            reviewList.TabIndex = 2;
            reviewList.SelectedIndexChanged += reviewList_SelectedIndexChanged;
            // 
            // detailGroup
            // 
            detailGroup.Controls.Add(customerLabel);
            detailGroup.Controls.Add(dessertInfoLabel);
            detailGroup.Controls.Add(scoreLabel);
            detailGroup.Location = new Point(12, 295);
            detailGroup.Name = "detailGroup";
            detailGroup.Size = new Size(576, 175);
            detailGroup.TabIndex = 3;
            detailGroup.TabStop = false;
            detailGroup.Text = "Review Details";
            // 
            // customerLabel
            // 
            customerLabel.AutoSize = true;
            customerLabel.Location = new Point(18, 40);
            customerLabel.Name = "customerLabel";
            customerLabel.Size = new Size(117, 32);
            customerLabel.TabIndex = 0;
            customerLabel.Text = "Customer:";
            // 
            // dessertInfoLabel
            // 
            dessertInfoLabel.AutoSize = true;
            dessertInfoLabel.Location = new Point(18, 80);
            dessertInfoLabel.Name = "dessertInfoLabel";
            dessertInfoLabel.Size = new Size(97, 32);
            dessertInfoLabel.TabIndex = 1;
            dessertInfoLabel.Text = "Dessert:";
            // 
            // scoreLabel
            // 
            scoreLabel.AutoSize = true;
            scoreLabel.Location = new Point(18, 120);
            scoreLabel.Name = "scoreLabel";
            scoreLabel.Size = new Size(80, 32);
            scoreLabel.TabIndex = 2;
            scoreLabel.Text = "Score:";
            // 
            // ReviewDisplay
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 490);
            Controls.Add(detailGroup);
            Controls.Add(reviewList);
            Controls.Add(dessertCombo);
            Controls.Add(dessertLabel);
            Name = "ReviewDisplay";
            Text = "Reviews";
            detailGroup.ResumeLayout(false);
            detailGroup.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label dessertLabel;
        private ComboBox dessertCombo;
        private ListBox reviewList;
        private GroupBox detailGroup;
        private Label customerLabel;
        private Label dessertInfoLabel;
        private Label scoreLabel;
    }
}

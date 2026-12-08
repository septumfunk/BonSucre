namespace BonSucre
{
    public partial class ReviewDisplay : Form
    {
        public ReviewDisplay()
        {
            InitializeComponent();
            Load += (s, e) => LoadDesserts();
        }

        private void LoadDesserts()
        {
            dessertCombo.DataSource = DessertDB.GetAllDesserts();
            dessertCombo.DisplayMember = nameof(Dessert.Name);
            dessertCombo.ValueMember = nameof(Dessert.DessertId);
        }

        private void dessertCombo_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (dessertCombo.SelectedItem is not Dessert dessert)
                return;

            reviewList.DataSource = ReviewDB.GetReviewsForDessert(dessert.DessertId);
            reviewList.DisplayMember = nameof(ReviewDetail.Summary);
            reviewList_SelectedIndexChanged(sender, e);
        }

        private void reviewList_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (reviewList.SelectedItem is not ReviewDetail review)
            {
                customerLabel.Text = "Customer:";
                dessertInfoLabel.Text = "Dessert:";
                scoreLabel.Text = "Score:";
                return;
            }

            customerLabel.Text = $"Customer: {review.CustomerName}";
            dessertInfoLabel.Text = $"Dessert: {review.DessertName} ({review.Price:C})";
            scoreLabel.Text = $"Score: {review.Score} / 5";
        }
    }
}

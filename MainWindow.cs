namespace BonSucre
{
    public partial class MainWindow : Form
    {
        public MainWindow()
        {
            InitializeComponent();
            Load += (s, e) => LoadCombos();
            addReview.Click += addReview_Click;
        }

        private void LoadCombos()
        {
            custCombo.DataSource = CustomerDB.GetAllCustomers();
            custCombo.DisplayMember = nameof(Customer.Name);
            custCombo.ValueMember = nameof(Customer.CustomerId);

            dessertCombo.DataSource = DessertDB.GetAllDesserts();
            dessertCombo.DisplayMember = nameof(Dessert.Name);
            dessertCombo.ValueMember = nameof(Dessert.DessertId);
        }

        private void addReview_Click(object? sender, EventArgs e)
        {
            if (custCombo.SelectedItem is not Customer customer
                || dessertCombo.SelectedItem is not Dessert dessert)
                return;

            if (!int.TryParse(reviewBox.Text, out int score) || score < 1 || score > 5)
            {
                MessageBox.Show("Score must be a whole number from 1 to 5.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ReviewDB.AddReview(new Review
            {
                CustomerId = customer.CustomerId,
                DessertId = dessert.DessertId,
                Score = score,
            });
            reviewBox.Clear();
            MessageBox.Show("Review added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void addCust_Click(object sender, EventArgs e)
        {
            new AddCustomer().ShowDialog();
            LoadCombos();
        }

        private void viewReviews_Click(object sender, EventArgs e)
            => new ReviewDisplay().ShowDialog();

        private void exitButton_Click(object sender, EventArgs e)
            => Close();

        private void addDessert_Click(object sender, EventArgs e)
        {
            new AddDessert().ShowDialog();
            LoadCombos();
        }
    }
}

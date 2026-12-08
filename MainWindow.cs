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
            custCombo.DisplayMember = nameof(DbStructure.Name);
            custCombo.ValueMember = nameof(DbStructure.CustomerId);

            dessertCombo.DataSource = DbConnect.GetAllDesserts();
            dessertCombo.DisplayMember = nameof(Dessert.Name);
            dessertCombo.ValueMember = nameof(Dessert.DessertId);
        }

        private void addReview_Click(object? sender, EventArgs e)
        {
            if (custCombo.SelectedItem is not DbStructure customer
                || dessertCombo.SelectedItem is not Dessert dessert)
                return;

            ReviewDB.AddReview(new Review
            {
                CustomerId = customer.CustomerId,
                DessertId = dessert.DessertId,
                Score = int.Parse(reviewBox.Text),
            });
            reviewBox.Clear();
            MessageBox.Show("Review added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void addCust_Click(object sender, EventArgs e)
        {
            new AddCustomer().ShowDialog();
            LoadCombos();
        }

        private void addDessert_Click(object sender, EventArgs e)
        {
            new AddDessert().ShowDialog();
            LoadCombos();
        }
    }
}

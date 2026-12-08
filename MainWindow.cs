namespace BonSucre
{
    public partial class MainWindow : Form
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void addCust_Click(object sender, EventArgs e)
            => new AddCustomer().ShowDialog();

        private void addDessert_Click(object sender, EventArgs e)
            => new AddDessert().ShowDialog();
    }
}

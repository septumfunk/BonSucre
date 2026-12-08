using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BonSucre
{
    public partial class AddCustomer : Form
    {
        public AddCustomer()
        {
            InitializeComponent();
        }

        private void custSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameBox.Text) || string.IsNullOrWhiteSpace(emailBox.Text) ||
                string.IsNullOrWhiteSpace(dobMonth.Text) || string.IsNullOrWhiteSpace(dobDay.Text) ||
                string.IsNullOrWhiteSpace(dobYear.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(dobMonth.Text, out int month) || month < 1 || month > 12 ||
                !int.TryParse(dobDay.Text, out int day) || day < 1 || day > 31 ||
                !int.TryParse(dobYear.Text, out int year) || year < 1900 || year > DateTime.Now.Year||
                !DateTime.TryParse($"{year}-{month}-{day}", out DateTime dob))
            {
                MessageBox.Show("Please enter a valid date of birth.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dob >= DateTime.Now)
            {
                MessageBox.Show("Do you think you were born in the future?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (dob >= DateTime.Now - TimeSpan.FromDays(1))
            {
                MessageBox.Show("Do you think you were born yesterday?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (CustomerDB.GetAllCustomers().Exists(c => c.Email.Equals(emailBox.Text, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("A customer with this email already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!emailBox.Text.Contains('@') || !emailBox.Text.Contains('.'))
            {
                MessageBox.Show("Please enter a valid email address.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CustomerDB.AddCustomer(new DbStructure
            {
                Name = nameBox.Text,
                Email = emailBox.Text,
                DateOfBirth = new DateTime(year, month, day)
            });

            MessageBox.Show("Customer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            nameBox.Clear();
            emailBox.Clear();
            dobMonth.Clear();
            dobDay.Clear();
            dobYear.Clear();
        }
    }
}

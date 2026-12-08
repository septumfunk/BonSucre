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
            Load += (s, e) => LoadExisting();
        }

        private void LoadExisting()
        {
            var items = CustomerDB.GetAllCustomers();
            items.Insert(0, new Customer { Name = "(New customer)" });
            existingEntry.DataSource = items;
            existingEntry.DisplayMember = nameof(Customer.Name);
        }

        private void existingEntry_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (existingEntry.SelectedItem is not Customer x)
                return;
            bool isNew = x.CustomerId == 0;
            nameBox.Text = isNew ? "" : x.Name;
            emailBox.Text = isNew ? "" : x.Email;
            dobMonth.Text = isNew ? "" : x.DateOfBirth.Month.ToString();
            dobDay.Text = isNew ? "" : x.DateOfBirth.Day.ToString();
            dobYear.Text = isNew ? "" : x.DateOfBirth.Year.ToString();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (existingEntry.SelectedItem is not Customer x || x.CustomerId == 0)
            {
                MessageBox.Show("Select an existing customer first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show($"Delete {x.Name} and all of its reviews?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            CustomerDB.DeleteCustomer(x.CustomerId);
            LoadExisting();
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

            var selected = (Customer)existingEntry.SelectedItem!;
            if (CustomerDB.GetAllCustomers().Exists(c => c.Email.Equals(emailBox.Text, StringComparison.OrdinalIgnoreCase)
                && c.CustomerId != selected.CustomerId))
            {
                MessageBox.Show("A customer with this email already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(emailBox.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Please enter a valid email address.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var customer = new Customer
            {
                CustomerId = selected.CustomerId,
                Name = nameBox.Text,
                Email = emailBox.Text,
                DateOfBirth = new DateTime(year, month, day)
            };

            if (selected.CustomerId == 0)
                CustomerDB.AddCustomer(customer);
            else
                CustomerDB.UpdateCustomer(customer);

            MessageBox.Show(selected.CustomerId == 0 ? "Customer added successfully!" : "Customer updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            nameBox.Clear();
            emailBox.Clear();
            dobMonth.Clear();
            dobDay.Clear();
            dobYear.Clear();
            LoadExisting();
        }
    }
}

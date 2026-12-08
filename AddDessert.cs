using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BonSucre
{
    public partial class AddDessert : Form
    {
        public AddDessert()
        {
            InitializeComponent();
            Load += (s, e) => LoadExisting();
        }

        private void LoadExisting()
        {
            var items = DessertDB.GetAllDesserts();
            items.Insert(0, new Dessert { Name = "(New dessert)" });
            existingEntry.DataSource = items;
            existingEntry.DisplayMember = nameof(Dessert.Name);
        }

        private void existingEntry_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (existingEntry.SelectedItem is not Dessert x)
                return;
            bool isNew = x.DessertId == 0;
            nameBox.Text = isNew ? "" : x.Name;
            priceBox.Text = isNew ? "" : x.Price.ToString("0.00");
            categBox.Text = isNew ? "" : x.Category;
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (existingEntry.SelectedItem is not Dessert x || x.DessertId == 0)
            {
                MessageBox.Show("Select an existing dessert first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show($"Delete {x.Name} and all of its reviews?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            DessertDB.DeleteDessert(x.DessertId);
            LoadExisting();
        }

        private void dessertSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameBox.Text) || string.IsNullOrWhiteSpace(priceBox.Text) ||
                string.IsNullOrWhiteSpace(categBox.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!double.TryParse(priceBox.Text, out double price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid price.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var selected = (Dessert)existingEntry.SelectedItem!;
            if (DessertDB.GetAllDesserts().Exists(d => d.Name.Equals(nameBox.Text, StringComparison.OrdinalIgnoreCase)
                && d.DessertId != selected.DessertId))
            {
                MessageBox.Show("A dessert with this name already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var dessert = new Dessert
            {
                DessertId = selected.DessertId,
                Name = nameBox.Text,
                Price = price,
                Category = categBox.Text,
            };

            if (selected.DessertId == 0)
                DessertDB.AddDessert(dessert);
            else
                DessertDB.UpdateDessert(dessert);

            MessageBox.Show(selected.DessertId == 0 ? "Dessert added successfully!" : "Dessert updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            nameBox.Clear();
            priceBox.Clear();
            categBox.Clear();
            LoadExisting();
        }
    }
}

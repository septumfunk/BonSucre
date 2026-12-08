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
        }

        private void dessertSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameBox.Text) || string.IsNullOrWhiteSpace(priceBox.Text) ||
                string.IsNullOrWhiteSpace(categBox.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!double.TryParse(priceBox.Text, out double price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (DessertDB.GetAllDesserts().Exists(d => d.Name.Equals(nameBox.Text, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("A dessert with this name already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DessertDB.AddDessert(new Dessert
            {
                Name = nameBox.Text,
                Price = price,
                Category = categBox.Text,
            });

            MessageBox.Show("Dessert added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            nameBox.Clear();
            priceBox.Clear();
            categBox.Clear();
        }
    }
}

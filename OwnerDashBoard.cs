using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class OwnerDashBoard : Form
    {
        // Property model class
        public class Property
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public decimal Price { get; set; }
            public string Location { get; set; }
            public string PropertyType { get; set; } // "Rent" or "Sale"
            public string Details { get; set; }
            public string ImagePath { get; set; }
            public byte[] ImageData { get; set; }
            public DateTime DatePosted { get; set; }
        }

        // Static list to store properties (in a real app, use a database)
        public static List<Property> ownerProperties = new List<Property>();
        private int currentOwnerId = 1; // Current logged-in owner ID

        public OwnerDashBoard()
        {
            InitializeComponent();
        }

        private void backbtn_Click(object sender, EventArgs e)
        {
            this.Close();

            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void OwnerDashBoard_Load(object sender, EventArgs e)
        {
            LoadProperties();
            UpdateStatistics();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var addPropertyForm = new AddPropertyForm())
            {
                if (addPropertyForm.ShowDialog() == DialogResult.OK)
                {
                    // Refresh the property list and statistics
                    LoadProperties();
                    UpdateStatistics();
                }
            }
        }

        private void LoadProperties()
        {
            listingsContainer.Controls.Clear();

            if (ownerProperties.Count == 0)
            {
                Label noPropertiesLabel = new Label();
                noPropertiesLabel.Text = "No properties listed yet.";
                noPropertiesLabel.Font = new Font("Segoe UI", 12F);
                noPropertiesLabel.Location = new Point(20, 20);
                noPropertiesLabel.ForeColor = Color.Gray;
                listingsContainer.Controls.Add(noPropertiesLabel);
                return;
            }

            int yPosition = 10;
            foreach (var property in ownerProperties)
            {
                Panel propertyPanel = CreatePropertyCard(property);
                propertyPanel.Location = new Point(10, yPosition);
                listingsContainer.Controls.Add(propertyPanel);
                yPosition += 330;
            }
        }

        private Panel CreatePropertyCard(Property property)
        {
            Panel card = new Panel();
            card.Size = new Size(1000, 300);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;

            // Image
            PictureBox propertyImage = new PictureBox();
            propertyImage.Size = new Size(250, 250);
            propertyImage.Location = new Point(15, 20);
            propertyImage.BorderStyle = BorderStyle.FixedSingle;
            propertyImage.SizeMode = PictureBoxSizeMode.StretchImage;

            if (property.ImageData != null && property.ImageData.Length > 0)
            {
                using (MemoryStream ms = new MemoryStream(property.ImageData))
                {
                    propertyImage.Image = Image.FromStream(ms);
                }
            }
            else
            {
                propertyImage.BackColor = Color.LightGray;
            }

            // Type Badge
            Label typeLabel = new Label();
            typeLabel.Text = property.PropertyType;
            typeLabel.BackColor = property.PropertyType == "Rent" ? Color.RoyalBlue : Color.Green;
            typeLabel.ForeColor = Color.White;
            typeLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            typeLabel.Size = new Size(70, 25);
            typeLabel.Location = new Point(25, 30);
            typeLabel.TextAlign = ContentAlignment.MiddleCenter;
            propertyImage.Controls.Add(typeLabel);

            // Title
            Label titleLabel = new Label();
            titleLabel.Text = property.Title;
            titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            titleLabel.Location = new Point(280, 20);
            titleLabel.Size = new Size(400, 30);
            titleLabel.AutoSize = false;
            card.Controls.Add(titleLabel);

            // Location
            Label locationLabel = new Label();
            locationLabel.Text = "📍 " + property.Location;
            locationLabel.Font = new Font("Segoe UI", 10F);
            locationLabel.Location = new Point(280, 55);
            locationLabel.Size = new Size(400, 25);
            card.Controls.Add(locationLabel);

            // Price
            Label priceLabel = new Label();
            priceLabel.Text = "₱" + property.Price.ToString("N0") + (property.PropertyType == "Rent" ? "/mo" : "");
            priceLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            priceLabel.ForeColor = Color.RoyalBlue;
            priceLabel.Location = new Point(280, 85);
            priceLabel.Size = new Size(200, 30);
            card.Controls.Add(priceLabel);

            // Details
            Label detailsLabel = new Label();
            detailsLabel.Text = property.Details;
            detailsLabel.Font = new Font("Segoe UI", 9F);
            detailsLabel.Location = new Point(280, 125);
            detailsLabel.Size = new Size(400, 80);
            detailsLabel.AutoSize = false;
            card.Controls.Add(detailsLabel);

    
            // Date Posted
            Label dateLabel = new Label();
            dateLabel.Text = "📅 Posted: " + property.DatePosted.ToString("yyyy-MM-dd");
            dateLabel.Font = new Font("Segoe UI", 9F);
            dateLabel.ForeColor = Color.Gray;
            dateLabel.Location = new Point(450, 210);
            dateLabel.Size = new Size(200, 20);
            card.Controls.Add(dateLabel);

            // Edit Button
            Button editBtn = new Button();
            editBtn.Text = "✏️ Edit";
            editBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            editBtn.Location = new Point(710, 220);
            editBtn.Size = new Size(90, 35);
            editBtn.BackColor = Color.RoyalBlue;
            editBtn.ForeColor = Color.White;
            editBtn.FlatStyle = FlatStyle.Flat;
            editBtn.Click += (s, e) => EditProperty(property);
            card.Controls.Add(editBtn);

            // Delete Button
            Button deleteBtn = new Button();
            deleteBtn.Text = "🗑️ Delete";
            deleteBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            deleteBtn.Location = new Point(810, 220);
            deleteBtn.Size = new Size(90, 35);
            deleteBtn.BackColor = Color.Red;
            deleteBtn.ForeColor = Color.White;
            deleteBtn.FlatStyle = FlatStyle.Flat;
            deleteBtn.Click += (s, e) => DeleteProperty(property);
            card.Controls.Add(deleteBtn);

            // View Public Button
            Button viewPublicBtn = new Button();
            viewPublicBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            viewPublicBtn.Location = new Point(910, 220);
            viewPublicBtn.Size = new Size(70, 35);
            viewPublicBtn.BackColor = Color.Gray;
            viewPublicBtn.ForeColor = Color.White;
            viewPublicBtn.FlatStyle = FlatStyle.Flat;
            card.Controls.Add(viewPublicBtn);

            card.Controls.Add(propertyImage);
            return card;
        }

        private void EditProperty(Property property)
        {
            MessageBox.Show("Edit functionality coming soon for: " + property.Title,
                            "Edit Property",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        private void DeleteProperty(Property property)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this property?",
                "Delete Property",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                ownerProperties.Remove(property);
                LoadProperties();
                UpdateStatistics();
            }
        }

        private void UpdateStatistics()
        {
            lblTotalListingsValue.Text = ownerProperties.Count.ToString();
            
           

            int forSale = ownerProperties.Count(p => p.PropertyType == "Sale");
            lblForSaleValue.Text = forSale.ToString();

            int forRent = ownerProperties.Count(p => p.PropertyType == "Rent");
            lblForRentValue.Text = forRent.ToString();
        }

        private void card2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class OwnerDashBoard : Form
    {
        public class Property
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public decimal Price { get; set; }
            public string Location { get; set; }
            public string PropertyType { get; set; }  // "Rent" or "Sale"
            public string Details { get; set; }
            public string ImagePath { get; set; }
            public byte[] ImageData { get; set; }
            public DateTime DatePosted { get; set; }
            public bool IsPublic { get; set; } = false;
        }

        // Shared list — CustomerDashboardForm reads from here
        public static List<Property> ownerProperties = new List<Property>();

        public OwnerDashBoard()
        {
            InitializeComponent();
        }

        // ── Add Logout button to the header panel ──
       

        private void OwnerDashBoard_Load(object sender, EventArgs e)
        {
            LoadProperties();
            UpdateStatistics();
        }

        private void OwnerDashBoard_Load_1(object sender, EventArgs e) => OwnerDashBoard_Load(sender, e);

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var addPropertyForm = new AddPropertyForm())
            {
                if (addPropertyForm.ShowDialog() == DialogResult.OK)
                {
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
                listingsContainer.Controls.Add(new Label
                {
                    Text = "No properties listed yet.",
                    Font = new Font("Segoe UI", 12F),
                    Location = new Point(20, 20),
                    ForeColor = Color.Gray,
                    AutoSize = true
                });
                return;
            }

            int yPos = 10;
            foreach (var property in ownerProperties)
            {
                Panel card = CreatePropertyCard(property);
                card.Location = new Point(10, yPos);
                listingsContainer.Controls.Add(card);
                yPos += 330;
            }
        }

        private Panel CreatePropertyCard(Property property)
        {
            Panel card = new Panel
            {
                Size = new Size(1000, 300),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Image
            PictureBox propertyImage = new PictureBox
            {
                Size = new Size(250, 250),
                Location = new Point(15, 20),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.LightGray
            };

            if (property.ImageData != null && property.ImageData.Length > 0)
            {
                using (var ms = new MemoryStream(property.ImageData))
                    propertyImage.Image = Image.FromStream(ms);
            }

            propertyImage.Controls.Add(new Label
            {
                Text = property.PropertyType,
                BackColor = property.PropertyType == "Rent" ? Color.RoyalBlue : Color.Green,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Size = new Size(70, 25),
                Location = new Point(25, 30),
                TextAlign = ContentAlignment.MiddleCenter
            });

            card.Controls.Add(new Label
            {
                Text = property.Title,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Location = new Point(280, 20),
                Size = new Size(400, 30),
                AutoSize = false
            });

            card.Controls.Add(new Label
            {
                Text = "📍 " + property.Location,
                Font = new Font("Segoe UI", 10F),
                Location = new Point(280, 55),
                Size = new Size(400, 25)
            });

            card.Controls.Add(new Label
            {
                Text = "₱" + property.Price.ToString("N0") +
                            (property.PropertyType == "Rent" ? "/mo" : ""),
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.RoyalBlue,
                Location = new Point(280, 85),
                Size = new Size(200, 30)
            });

            card.Controls.Add(new Label
            {
                Text = property.Details,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(280, 125),
                Size = new Size(400, 80),
                AutoSize = false
            });

            card.Controls.Add(new Label
            {
                Text = "📅 Posted: " + property.DatePosted.ToString("yyyy-MM-dd"),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray,
                Location = new Point(450, 210),
                Size = new Size(200, 20)
            });

            // Edit
            Button editBtn = new Button
            {
                Text = "✏️ Edit",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(610, 220),
                Size = new Size(90, 35),
                BackColor = Color.RoyalBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            editBtn.Click += (s, e) => EditProperty(property);
            card.Controls.Add(editBtn);

            // Delete
            Button deleteBtn = new Button
            {
                Text = "🗑️ Delete",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(710, 220),
                Size = new Size(90, 35),
                BackColor = Color.Red,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            deleteBtn.Click += (s, e) => DeleteProperty(property);
            card.Controls.Add(deleteBtn);

            // ── View Public toggle ──
            Button viewPublicBtn = new Button
            {
                Text = property.IsPublic ? "✅ Public" : "👁 View Public",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(810, 220),
                Size = new Size(110, 35),
                BackColor = property.IsPublic ? Color.SeaGreen : Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            viewPublicBtn.Click += (s, e) =>
            {
                property.IsPublic = !property.IsPublic;
                viewPublicBtn.Text = property.IsPublic ? "✅ Public" : "👁 View Public";
                viewPublicBtn.BackColor = property.IsPublic ? Color.SeaGreen : Color.Gray;

                MessageBox.Show(
                    property.IsPublic
                        ? $"\"{property.Title}\" is now visible to customers."
                        : $"\"{property.Title}\" has been hidden from customers.",
                    property.IsPublic ? "Published" : "Unpublished",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };
            card.Controls.Add(viewPublicBtn);

            card.Controls.Add(propertyImage);
            return card;
        }

        private void EditProperty(Property property)
        {
            MessageBox.Show("Edit functionality coming soon for: " + property.Title,
                            "Edit Property", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeleteProperty(Property property)
        {
            if (MessageBox.Show("Are you sure you want to delete this property?",
                                "Delete Property", MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                ownerProperties.Remove(property);
                LoadProperties();
                UpdateStatistics();
            }
        }

        private void UpdateStatistics()
        {
            lblTotalListingsValue.Text = ownerProperties.Count.ToString();
            lblForSaleValue.Text = ownerProperties.Count(p => p.PropertyType == "Sale").ToString();
            lblForRentValue.Text = ownerProperties.Count(p => p.PropertyType == "Rent").ToString();
        }

        private void card2_Paint(object sender, PaintEventArgs e) { }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
         "Are you sure you want to logout?",
         "Logout",
         MessageBoxButtons.YesNo,
         MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                LoginPage loginPage = new LoginPage();
                loginPage.Show();
                this.Close();
            }
        }
    }
}
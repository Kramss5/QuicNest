using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class BrowseAllForm : Form
    {
        public BrowseAllForm()
        {
            InitializeComponent();
        }

        private void BrowseAllForm_Load(object sender, EventArgs e)
        {
            LoadAllProperties();
        }

        private void LoadAllProperties()
        {
            propertiesPanel.Controls.Clear();
            propertiesPanel.AutoScrollPosition = new Point(0, 0);

            var properties = OwnerDashBoard.ownerProperties
                .OrderByDescending(p => p.DatePosted)
                .ToList();

            int houseCount = properties.Count(p => p.Details.ToLower().Contains("house"));
            int condoCount = properties.Count(p => p.Details.ToLower().Contains("condo"));
            int apartmentCount = properties.Count(p =>
                p.Details.ToLower().Contains("apartment") ||
                p.Details.ToLower().Contains("studio"));

            labelHouseListings.Text = $"{houseCount} listing{(houseCount == 1 ? "" : "s")}";
            labelCondoListings.Text = $"{condoCount} listing{(condoCount == 1 ? "" : "s")}";
            labelApartmentListings.Text = $"{apartmentCount} listing{(apartmentCount == 1 ? "" : "s")}";

            labelFeaturedSub.Text = $"{properties.Count} total propert{(properties.Count == 1 ? "y" : "ies")} available";

            if (properties.Count == 0)
            {
                Panel emptyPanel = new Panel
                {
                    Size = new Size(990, 150),
                    Location = new Point(10, 10),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                emptyPanel.Controls.Add(new Label
                {
                    Text = "No properties available yet.",
                    Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(55, 65, 81),
                    AutoSize = true,
                    Location = new Point(25, 35)
                });

                emptyPanel.Controls.Add(new Label
                {
                    Text = "Properties added by owners will appear here.",
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = Color.Gray,
                    AutoSize = true,
                    Location = new Point(25, 75)
                });

                propertiesPanel.Controls.Add(emptyPanel);
                propertiesPanel.AutoScrollMinSize = new Size(0, 180);
                return;
            }

            int cardWidth = 310;
            int cardHeight = 330;
            int gap = 22;
            int columns = 3;
            int col = 0;
            int row = 0;

            foreach (var property in properties)
            {
                Panel card = CreatePropertyCard(property);
                card.Location = new Point(
                    10 + col * (cardWidth + gap),
                    10 + row * (cardHeight + gap));

                propertiesPanel.Controls.Add(card);

                col++;

                if (col >= columns)
                {
                    col = 0;
                    row++;
                }
            }

            int rows = (int)Math.Ceiling(properties.Count / (double)columns);
            propertiesPanel.AutoScrollMinSize = new Size(0, rows * (cardHeight + gap) + 25);
        }

        private Panel CreatePropertyCard(OwnerDashBoard.Property property)
        {
            Panel card = new Panel
            {
                Size = new Size(310, 330),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            PictureBox imageBox = new PictureBox
            {
                Size = new Size(310, 155),
                Location = new Point(0, 0),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.FromArgb(226, 232, 240)
            };

            if (property.ImageData != null && property.ImageData.Length > 0)
            {
                using (var ms = new MemoryStream(property.ImageData))
                {
                    imageBox.Image = Image.FromStream(ms);
                }
            }

            Label badge = new Label
            {
                Text = property.PropertyType == "Rent" ? "For Rent" : "For Sale",
                BackColor = property.PropertyType == "Rent"
                    ? Color.FromArgb(37, 99, 235)
                    : Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(8, 4, 8, 4),
                Location = new Point(10, 10)
            };

            imageBox.Controls.Add(badge);
            card.Controls.Add(imageBox);

            card.Controls.Add(new Label
            {
                Text = string.IsNullOrWhiteSpace(property.Title) ? "Untitled Property" : property.Title,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                Location = new Point(12, 168),
                Size = new Size(285, 40),
                AutoEllipsis = true
            });

            card.Controls.Add(new Label
            {
                Text = "📍 " + (string.IsNullOrWhiteSpace(property.Location) ? "No location" : property.Location),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(107, 114, 128),
                Location = new Point(12, 210),
                Size = new Size(285, 22),
                AutoEllipsis = true
            });

            card.Controls.Add(new Label
            {
                Text = string.IsNullOrWhiteSpace(property.Details) ? "No details provided." : property.Details,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(75, 85, 99),
                Location = new Point(12, 235),
                Size = new Size(285, 42),
                AutoEllipsis = true
            });

            card.Controls.Add(new Label
            {
                Text = FormatPrice(property),
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235),
                Location = new Point(12, 287),
                Size = new Size(170, 28)
            });

            card.Controls.Add(new Label
            {
                Text = property.DatePosted.ToString("MMM dd, yyyy"),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(180, 291),
                Size = new Size(115, 22)
            });

            return card;
        }

        private string FormatPrice(OwnerDashBoard.Property property)
        {
            string price = "₱" + property.Price.ToString("N0");

            if (property.PropertyType == "Rent")
            {
                price += "/mo";
            }

            return price;
        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }
    }
}

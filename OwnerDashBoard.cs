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

        public static List<Property> ownerProperties = new List<Property>();

        private readonly Color PrimaryBlue = Color.FromArgb(37, 99, 235);
        private readonly Color SuccessGreen = Color.FromArgb(22, 163, 74);
        private readonly Color DangerRed = Color.FromArgb(220, 38, 38);
        private readonly Color MutedGray = Color.FromArgb(107, 114, 128);
        private readonly Color LightBackground = Color.FromArgb(245, 245, 245);

        public OwnerDashBoard()
        {
            InitializeComponent();

            listingsContainer.AutoScroll = true;
            listingsContainer.BackColor = LightBackground;
        }

        private void OwnerDashBoard_Load(object sender, EventArgs e)
        {
            LoadProperties();
            UpdateStatistics();
        }

        private void OwnerDashBoard_Load_1(object sender, EventArgs e)
        {
            OwnerDashBoard_Load(sender, e);
        }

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
            listingsContainer.AutoScrollPosition = new Point(0, 0);

            if (ownerProperties.Count == 0)
            {
                Panel emptyPanel = new Panel
                {
                    Size = new Size(1000, 160),
                    Location = new Point(10, 10),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                emptyPanel.Controls.Add(new Label
                {
                    Text = "No properties listed yet.",
                    Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(55, 65, 81),
                    AutoSize = true,
                    Location = new Point(24, 35)
                });

                emptyPanel.Controls.Add(new Label
                {
                    Text = "Click Add Property to create your first listing.",
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = MutedGray,
                    AutoSize = true,
                    Location = new Point(24, 75)
                });

                listingsContainer.Controls.Add(emptyPanel);
                listingsContainer.AutoScrollMinSize = new Size(0, 190);
                return;
            }

            int yPos = 10;
            int cardGap = 18;
            int cardHeight = 285;

            var properties = ownerProperties
                .OrderByDescending(p => p.DatePosted)
                .ToList();

            foreach (var property in properties)
            {
                Panel card = CreatePropertyCard(property);
                card.Location = new Point(10, yPos);
                listingsContainer.Controls.Add(card);

                yPos += cardHeight + cardGap;
            }

            listingsContainer.AutoScrollMinSize = new Size(0, yPos + 10);
        }

        private Panel CreatePropertyCard(Property property)
        {
            Panel card = new Panel
            {
                Size = new Size(1000, 285),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            PictureBox propertyImage = new PictureBox
            {
                Size = new Size(240, 230),
                Location = new Point(18, 25),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.FromArgb(229, 231, 235)
            };

            if (property.ImageData != null && property.ImageData.Length > 0)
            {
                using (var ms = new MemoryStream(property.ImageData))
                {
                    propertyImage.Image = Image.FromStream(ms);
                }
            }

            Label typeBadge = new Label
            {
                Text = property.PropertyType == "Rent" ? "For Rent" : "For Sale",
                BackColor = property.PropertyType == "Rent" ? PrimaryBlue : SuccessGreen,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(8, 4, 8, 4),
                Location = new Point(12, 12)
            };

            propertyImage.Controls.Add(typeBadge);
            card.Controls.Add(propertyImage);

            Label titleLabel = new Label
            {
                Text = string.IsNullOrWhiteSpace(property.Title) ? "Untitled Property" : property.Title,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                Location = new Point(280, 25),
                Size = new Size(430, 34),
                AutoEllipsis = true
            };
            card.Controls.Add(titleLabel);

            Label locationLabel = new Label
            {
                Text = "📍 " + (string.IsNullOrWhiteSpace(property.Location) ? "No location provided" : property.Location),
                Font = new Font("Segoe UI", 10F),
                ForeColor = MutedGray,
                Location = new Point(280, 62),
                Size = new Size(430, 24),
                AutoEllipsis = true
            };
            card.Controls.Add(locationLabel);

            Label priceLabel = new Label
            {
                Text = FormatPrice(property),
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = PrimaryBlue,
                Location = new Point(280, 94),
                Size = new Size(260, 34)
            };
            card.Controls.Add(priceLabel);

            Label detailsLabel = new Label
            {
                Text = string.IsNullOrWhiteSpace(property.Details) ? "No property details provided." : property.Details,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(75, 85, 99),
                Location = new Point(280, 138),
                Size = new Size(430, 70),
                AutoEllipsis = true
            };
            card.Controls.Add(detailsLabel);

            Label postedLabel = new Label
            {
                Text = "📅 Posted: " + property.DatePosted.ToString("MMM dd, yyyy"),
                Font = new Font("Segoe UI", 9F),
                ForeColor = MutedGray,
                Location = new Point(280, 220),
                Size = new Size(220, 22)
            };
            card.Controls.Add(postedLabel);

            Label visibilityLabel = new Label
            {
                Text = property.IsPublic ? "Visible to customers" : "Hidden from customers",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = property.IsPublic ? SuccessGreen : MutedGray,
                Location = new Point(510, 220),
                Size = new Size(180, 22)
            };
            card.Controls.Add(visibilityLabel);

            Button editBtn = CreateActionButton("✏ Edit", PrimaryBlue, new Point(740, 70));
            editBtn.Click += (s, e) => EditProperty(property);
            card.Controls.Add(editBtn);

            Button deleteBtn = CreateActionButton("🗑 Delete", DangerRed, new Point(740, 115));
            deleteBtn.Click += (s, e) => DeleteProperty(property);
            card.Controls.Add(deleteBtn);

            Button publicBtn = CreateActionButton(
                property.IsPublic ? "✅ Public" : "👁 Publish",
                property.IsPublic ? SuccessGreen : MutedGray,
                new Point(740, 160));

            publicBtn.Click += (s, e) =>
            {
                property.IsPublic = !property.IsPublic;

                publicBtn.Text = property.IsPublic ? "✅ Public" : "👁 Publish";
                publicBtn.BackColor = property.IsPublic ? SuccessGreen : MutedGray;

                visibilityLabel.Text = property.IsPublic
                    ? "Visible to customers"
                    : "Hidden from customers";

                visibilityLabel.ForeColor = property.IsPublic ? SuccessGreen : MutedGray;

                UpdateStatistics();

                MessageBox.Show(
                    property.IsPublic
                        ? $"\"{property.Title}\" is now visible to customers."
                        : $"\"{property.Title}\" has been hidden from customers.",
                    property.IsPublic ? "Published" : "Unpublished",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            card.Controls.Add(publicBtn);

            return card;
        }

        private Button CreateActionButton(string text, Color backColor, Point location)
        {
            Button button = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = location,
                Size = new Size(130, 36),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        private string FormatPrice(Property property)
        {
            string price = "₱" + property.Price.ToString("N0");

            if (property.PropertyType == "Rent")
            {
                price += "/mo";
            }

            return price;
        }

        private void EditProperty(Property property)
        {
            using (Form editForm = new Form())
            {
                editForm.Text = "Edit Property";
                editForm.Size = new Size(520, 560);
                editForm.StartPosition = FormStartPosition.CenterParent;
                editForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                editForm.MaximizeBox = false;
                editForm.MinimizeBox = false;
                editForm.BackColor = LightBackground;

                Label lblTitle = CreateEditLabel("Title", 30, 25);
                TextBox txtTitle = CreateEditTextBox(property.Title, 30, 50, 430);

                Label lblLocation = CreateEditLabel("Location", 30, 90);
                TextBox txtLocation = CreateEditTextBox(property.Location, 30, 115, 430);

                Label lblPrice = CreateEditLabel("Price", 30, 155);
                NumericUpDown numPrice = new NumericUpDown
                {
                    Location = new Point(30, 180),
                    Size = new Size(430, 28),
                    Maximum = 1000000000,
                    Minimum = 0,
                    Value = property.Price > 1000000000 ? 1000000000 : property.Price,
                    Font = new Font("Segoe UI", 10F),
                    ThousandsSeparator = true
                };

                Label lblType = CreateEditLabel("Listing Type", 30, 220);
                ComboBox cmbType = new ComboBox
                {
                    Location = new Point(30, 245),
                    Size = new Size(430, 28),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 10F)
                };
                cmbType.Items.AddRange(new object[] { "Rent", "Sale" });
                cmbType.SelectedItem = property.PropertyType == "Sale" ? "Sale" : "Rent";

                Label lblDetails = CreateEditLabel("Details", 30, 285);
                TextBox txtDetails = new TextBox
                {
                    Text = property.Details,
                    Location = new Point(30, 310),
                    Size = new Size(430, 80),
                    Multiline = true,
                    Font = new Font("Segoe UI", 10F),
                    ScrollBars = ScrollBars.Vertical
                };

                CheckBox chkPublic = new CheckBox
                {
                    Text = "Visible to customers",
                    Checked = property.IsPublic,
                    Location = new Point(30, 405),
                    Size = new Size(220, 25),
                    Font = new Font("Segoe UI", 10F)
                };

                Button btnSave = new Button
                {
                    Text = "Save Changes",
                    Location = new Point(250, 455),
                    Size = new Size(120, 38),
                    BackColor = PrimaryBlue,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    DialogResult = DialogResult.OK
                };
                btnSave.FlatAppearance.BorderSize = 0;

                Button btnCancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(380, 455),
                    Size = new Size(80, 38),
                    BackColor = MutedGray,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    DialogResult = DialogResult.Cancel
                };
                btnCancel.FlatAppearance.BorderSize = 0;

                editForm.Controls.Add(lblTitle);
                editForm.Controls.Add(txtTitle);
                editForm.Controls.Add(lblLocation);
                editForm.Controls.Add(txtLocation);
                editForm.Controls.Add(lblPrice);
                editForm.Controls.Add(numPrice);
                editForm.Controls.Add(lblType);
                editForm.Controls.Add(cmbType);
                editForm.Controls.Add(lblDetails);
                editForm.Controls.Add(txtDetails);
                editForm.Controls.Add(chkPublic);
                editForm.Controls.Add(btnSave);
                editForm.Controls.Add(btnCancel);

                editForm.AcceptButton = btnSave;
                editForm.CancelButton = btnCancel;

                if (editForm.ShowDialog(this) == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtTitle.Text))
                    {
                        MessageBox.Show(
                            "Title is required.",
                            "Validation Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(txtLocation.Text))
                    {
                        MessageBox.Show(
                            "Location is required.",
                            "Validation Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    property.Title = txtTitle.Text.Trim();
                    property.Location = txtLocation.Text.Trim();
                    property.Price = numPrice.Value;
                    property.PropertyType = cmbType.SelectedItem.ToString();
                    property.Details = txtDetails.Text.Trim();
                    property.IsPublic = chkPublic.Checked;

                    LoadProperties();
                    UpdateStatistics();

                    MessageBox.Show(
                        "Property updated successfully.",
                        "Updated",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private Label CreateEditLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(200, 22),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81)
            };
        }

        private TextBox CreateEditTextBox(string text, int x, int y, int width)
        {
            return new TextBox
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 28),
                Font = new Font("Segoe UI", 10F)
            };
        }

        private void DeleteProperty(Property property)
        {
            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to delete \"{property.Title}\"?",
                "Delete Property",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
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

            if (lblTotalViewsValue != null)
            {
                lblTotalViewsValue.Text = ownerProperties.Count(p => p.IsPublic).ToString();
            }
        }

        private void card2_Paint(object sender, PaintEventArgs e)
        {
        }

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

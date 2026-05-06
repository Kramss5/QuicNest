using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class CustomerDashboardForm : Form
    {
        private readonly string _searchPlaceholder = "Search by location, title...";

        public CustomerDashboardForm()
        {
            InitializeComponent();

            txtSearch.Text = _searchPlaceholder;
            txtSearch.ForeColor = Color.FromArgb(160, 160, 160);
            txtSearch.GotFocus += TxtSearch_GotFocus;
            txtSearch.LostFocus += TxtSearch_LostFocus;
            txtSearch.TextChanged += (s, e) => RefreshCards();

            cmbListingType.SelectedIndexChanged += (s, e) => RefreshCards();
            cmbPropertyType.SelectedIndexChanged += (s, e) => RefreshCards();

            cmbListingType.SelectedIndex = 0;
            cmbPropertyType.SelectedIndex = 0;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            RefreshCards();
        }

        private void RefreshCards()
        {
            pnlCards.Controls.Clear();
            pnlCards.AutoScrollPosition = new Point(0, 0);

            string searchText = txtSearch.Text == _searchPlaceholder
                ? ""
                : txtSearch.Text.Trim().ToLower();

            string listingFilter = cmbListingType.SelectedItem?.ToString() ?? "All";
            string propertyFilter = cmbPropertyType.SelectedItem?.ToString() ?? "All Types";

            var publicProps = OwnerDashBoard.ownerProperties
                .Where(p => p.IsPublic)
                .Where(p => string.IsNullOrEmpty(searchText) ||
                            p.Title.ToLower().Contains(searchText) ||
                            p.Location.ToLower().Contains(searchText))
                .Where(p => listingFilter == "All" ||
                            (listingFilter == "For Rent" && p.PropertyType == "Rent") ||
                            (listingFilter == "For Sale" && p.PropertyType == "Sale"))
                .Where(p => propertyFilter == "All Types" ||
                            p.Details.ToLower().Contains(propertyFilter.ToLower()) ||
                            p.PropertyType.ToLower().Contains(propertyFilter.ToLower()))
                .Where(p => p.Price <= trkPrice.Value)
                .ToList();

            lblPageSub.Text = $"{publicProps.Count} propert{(publicProps.Count == 1 ? "y" : "ies")} available";

            if (publicProps.Count == 0)
            {
                Label empty = new Label
                {
                    Text = "No properties found.",
                    Font = new Font("Segoe UI", 12F),
                    ForeColor = Color.FromArgb(150, 150, 150),
                    AutoSize = true,
                    Location = new Point(12, 12)
                };

                pnlCards.Controls.Add(empty);
                pnlCards.AutoScrollMinSize = new Size(0, 0);
                return;
            }

            int cardW = 318;
            int cardH = 300;
            int gap = 28;
            int col = 0;
            int row = 0;
            int columns = 3;

            Color[] colors =
            {
                Color.FromArgb(226, 232, 240),
                Color.FromArgb(30, 41, 59),
                Color.FromArgb(199, 210, 224),
                Color.FromArgb(209, 231, 221),
                Color.FromArgb(255, 243, 205),
                Color.FromArgb(237, 211, 255)
            };

            for (int i = 0; i < publicProps.Count; i++)
            {
                pnlCards.Controls.Add(BuildCustomerCard(
                    publicProps[i],
                    col * (cardW + gap),
                    row * (cardH + gap),
                    cardW,
                    cardH,
                    colors[i % colors.Length]));

                col++;

                if (col >= columns)
                {
                    col = 0;
                    row++;
                }
            }

            int rows = (int)Math.Ceiling(publicProps.Count / (double)columns);
            pnlCards.AutoScrollMinSize = new Size(0, rows * (cardH + gap));
        }

        private Panel BuildCustomerCard(
            OwnerDashBoard.Property prop,
            int x,
            int y,
            int cardW,
            int cardH,
            Color imgBg)
        {
            Panel card = new Panel
            {
                Size = new Size(cardW, cardH),
                Location = new Point(x, y),
                BackColor = Color.White
            };

            Panel imgPanel = new Panel
            {
                Size = new Size(cardW, 150),
                Location = new Point(0, 0),
                BackColor = imgBg
            };

            if (prop.ImageData != null && prop.ImageData.Length > 0)
            {
                PictureBox pb = new PictureBox
                {
                    Size = new Size(cardW, 150),
                    Location = new Point(0, 0),
                    SizeMode = PictureBoxSizeMode.StretchImage
                };

                using (var ms = new MemoryStream(prop.ImageData))
                {
                    pb.Image = Image.FromStream(ms);
                }

                imgPanel.Controls.Add(pb);
            }

            imgPanel.Controls.Add(new Label
            {
                Text = prop.PropertyType == "Rent" ? "For Rent" : "For Sale",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = prop.PropertyType == "Rent"
                    ? Color.FromArgb(37, 99, 235)
                    : Color.FromArgb(22, 163, 74),
                AutoSize = true,
                Location = new Point(10, 10),
                Padding = new Padding(6, 3, 6, 3)
            });

            card.Controls.Add(imgPanel);

            card.Controls.Add(new Label
            {
                Text = prop.Title,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 20, 20),
                Size = new Size(cardW - 24, 40),
                Location = new Point(12, 158)
            });

            card.Controls.Add(new Label
            {
                Text = "📍 " + prop.Location,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(110, 110, 110),
                AutoSize = true,
                Location = new Point(12, 200)
            });

            card.Controls.Add(new Label
            {
                Text = prop.Details,
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(130, 130, 130),
                Size = new Size(cardW - 24, 30),
                Location = new Point(12, 220)
            });

            card.Controls.Add(new Label
            {
                Text = "₱" + prop.Price.ToString("N0") +
                       (prop.PropertyType == "Rent" ? "/mo" : ""),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235),
                AutoSize = true,
                Location = new Point(12, 252)
            });

            card.Controls.Add(new Label
            {
                Text = prop.PropertyType == "Rent" ? "Rent" : "Sale",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(100, 100, 100),
                BackColor = Color.FromArgb(240, 240, 240),
                AutoSize = true,
                Padding = new Padding(6, 2, 6, 2),
                Location = new Point(cardW - 60, 258)
            });

            return card;
        }

        private void TxtSearch_GotFocus(object sender, EventArgs e)
        {
            if (txtSearch.Text == _searchPlaceholder)
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.FromArgb(60, 60, 60);
            }
        }

        private void TxtSearch_LostFocus(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = _searchPlaceholder;
                txtSearch.ForeColor = Color.FromArgb(160, 160, 160);
            }
        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
            LoginPage lp = new LoginPage();
            lp.Show();
            this.Close();
        }

        private void trkPrice_Scroll(object sender, EventArgs e)
        {
            int val = trkPrice.Value;

            lblMaxPrice.Text = val >= 1_000_000
                ? $"Max Price: ₱{val / 1_000_000.0:0.#}M"
                : $"Max Price: ₱{val:N0}";

            RefreshCards();
        }

        private void pnlNav_Paint(object sender, PaintEventArgs e)
        {
        }

        private void pnlCards_Paint(object sender, PaintEventArgs e)
        {
        }

        private void CustomerDashboardForm_Load(object sender, EventArgs e)
        {

        }
    }
}

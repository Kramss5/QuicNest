using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class BuyForm : Form
    {
        public BuyForm()
        {
            InitializeComponent();
        }

        private void BuyForm_Load(object sender, EventArgs e)
        {
            LoadBuyProperties();
        }

        private void LoadBuyProperties()
        {
            listingsPanel.Controls.Clear();
            listingsPanel.AutoScrollPosition = new Point(0, 0);

            var buyProperties = OwnerDashBoard.ownerProperties
                .Where(p => p.PropertyType == "Sale")
                .OrderByDescending(p => p.DatePosted)
                .ToList();

            lblCount.Text = $"{buyProperties.Count} sale propert{(buyProperties.Count == 1 ? "y" : "ies")} available";
            if (buyProperties.Count == 0)
            {
                Panel emptyPanel = new Panel
                {
                    Size = new Size(listingsPanel.ClientSize.Width - 25, 150),
                    Location = new Point(10, 10),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                };

                emptyPanel.Controls.Add(new Label
                {
                    Text = "No For Sale properties available yet.",
                    Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(55, 65, 81),
                    AutoSize = true,
                    Location = new Point(25, 35)
                });

                emptyPanel.Controls.Add(new Label
                {
                    Text = "For Sale listings added by property owners will appear here.",
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = Color.Gray,
                    AutoSize = true,
                    Location = new Point(25, 75)
                });

                listingsPanel.Controls.Add(emptyPanel);
                listingsPanel.AutoScrollMinSize = new Size(0, 180);
                return;
            }

            int x = 10;
            int y = 10;
            int cardWidth = 300;
            int cardHeight = 330;
            int gap = 25;
            int columns = 3;
            int col = 0;

            foreach (var property in buyProperties)
            {
                Panel card = CreateBuyCard(property);
                card.Location = new Point(x + (col * (cardWidth + gap)), y);
                listingsPanel.Controls.Add(card);

                col++;

                if (col >= columns)
                {
                    col = 0;
                    y += cardHeight + gap;
                }
            }

            int rows = (int)Math.Ceiling(buyProperties.Count / (double)columns);
            listingsPanel.AutoScrollMinSize = new Size(0, rows * (cardHeight + gap) + 20);
        }

        private Panel CreateBuyCard(OwnerDashBoard.Property property)
        {
            Panel card = new Panel
            {
                Size = new Size(300, 330),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            PictureBox imageBox = new PictureBox
            {
                Size = new Size(300, 150),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(226, 232, 240),
                SizeMode = PictureBoxSizeMode.StretchImage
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
                Text = "For Sale",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(37, 99, 235),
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
                Location = new Point(12, 165),
                Size = new Size(275, 40),
                AutoEllipsis = true
            });

            card.Controls.Add(new Label
            {
                Text = "📍 " + (string.IsNullOrWhiteSpace(property.Location) ? "No location" : property.Location),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(107, 114, 128),
                Location = new Point(12, 208),
                Size = new Size(275, 22),
                AutoEllipsis = true
            });

            card.Controls.Add(new Label
            {
                Text = string.IsNullOrWhiteSpace(property.Details) ? "No details provided." : property.Details,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(75, 85, 99),
                Location = new Point(12, 232),
                Size = new Size(275, 45),
                AutoEllipsis = true
            });

            card.Controls.Add(new Label
            {
                Text = "₱" + property.Price.ToString("N0") + "/mo",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235),
                Location = new Point(12, 285),
                Size = new Size(160, 28)
            });

            card.Controls.Add(new Label
            {
                Text = property.DatePosted.ToString("MMM dd, yyyy"),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(170, 288),
                Size = new Size(115, 22)
            });

            return card;
        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();

            Form1 form1 = new Form1();
             form1.Show();
             this.Hide();
        }

        private void listingsPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

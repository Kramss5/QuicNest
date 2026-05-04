namespace FinalProject
{
    partial class BrowseAllForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelPropHub;
        private System.Windows.Forms.Button BackBtn;

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelSubtitle;

        private System.Windows.Forms.Panel panelHouse;
        private System.Windows.Forms.Label labelHouseListings;
        private System.Windows.Forms.Label labelHouse;

        private System.Windows.Forms.Panel panelCondo;
        private System.Windows.Forms.Label labelCondoListings;
        private System.Windows.Forms.Label labelCondo;

        private System.Windows.Forms.Panel panelApartment;
        private System.Windows.Forms.Label labelApartmentListings;
        private System.Windows.Forms.Label labelApartment;

        private System.Windows.Forms.Label labelFeatured;
        private System.Windows.Forms.Label labelFeaturedSub;
        private System.Windows.Forms.Panel propertiesPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelPropHub = new System.Windows.Forms.Label();
            this.BackBtn = new System.Windows.Forms.Button();

            this.labelTitle = new System.Windows.Forms.Label();
            this.labelSubtitle = new System.Windows.Forms.Label();

            this.panelHouse = new System.Windows.Forms.Panel();
            this.labelHouseListings = new System.Windows.Forms.Label();
            this.labelHouse = new System.Windows.Forms.Label();

            this.panelCondo = new System.Windows.Forms.Panel();
            this.labelCondoListings = new System.Windows.Forms.Label();
            this.labelCondo = new System.Windows.Forms.Label();

            this.panelApartment = new System.Windows.Forms.Panel();
            this.labelApartmentListings = new System.Windows.Forms.Label();
            this.labelApartment = new System.Windows.Forms.Label();

            this.labelFeatured = new System.Windows.Forms.Label();
            this.labelFeaturedSub = new System.Windows.Forms.Label();
            this.propertiesPanel = new System.Windows.Forms.Panel();

            this.panelHeader.SuspendLayout();
            this.panelHouse.SuspendLayout();
            this.panelCondo.SuspendLayout();
            this.panelApartment.SuspendLayout();
            this.SuspendLayout();

            // panelHeader
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.panelHeader.Controls.Add(this.labelPropHub);
            this.panelHeader.Controls.Add(this.BackBtn);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1100, 70);
            this.panelHeader.TabIndex = 0;

            // labelPropHub
            this.labelPropHub.AutoSize = true;
            this.labelPropHub.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.labelPropHub.ForeColor = System.Drawing.Color.White;
            this.labelPropHub.Location = new System.Drawing.Point(32, 15);
            this.labelPropHub.Name = "labelPropHub";
            this.labelPropHub.Size = new System.Drawing.Size(184, 41);
            this.labelPropHub.TabIndex = 0;
            this.labelPropHub.Text = "🏠 QuickNest";

            // BackBtn
            this.BackBtn.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.BackBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BackBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BackBtn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.BackBtn.ForeColor = System.Drawing.Color.White;
            this.BackBtn.Location = new System.Drawing.Point(980, 18);
            this.BackBtn.Name = "BackBtn";
            this.BackBtn.Size = new System.Drawing.Size(90, 34);
            this.BackBtn.TabIndex = 1;
            this.BackBtn.Text = "← Back";
            this.BackBtn.UseVisualStyleBackColor = false;
            this.BackBtn.Click += new System.EventHandler(this.BackBtn_Click);

            // labelTitle
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.labelTitle.Location = new System.Drawing.Point(40, 95);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(341, 45);
            this.labelTitle.TabIndex = 1;
            this.labelTitle.Text = "Browse All Properties";

            // labelSubtitle
            this.labelSubtitle.AutoSize = true;
            this.labelSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelSubtitle.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.labelSubtitle.Location = new System.Drawing.Point(45, 145);
            this.labelSubtitle.Name = "labelSubtitle";
            this.labelSubtitle.Size = new System.Drawing.Size(391, 19);
            this.labelSubtitle.TabIndex = 2;
            this.labelSubtitle.Text = "View every property added by owners in one clean place.";

            // panelHouse
            this.panelHouse.BackColor = System.Drawing.Color.White;
            this.panelHouse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelHouse.Controls.Add(this.labelHouseListings);
            this.panelHouse.Controls.Add(this.labelHouse);
            this.panelHouse.Location = new System.Drawing.Point(45, 185);
            this.panelHouse.Name = "panelHouse";
            this.panelHouse.Size = new System.Drawing.Size(315, 95);
            this.panelHouse.TabIndex = 3;

            // labelHouse
            this.labelHouse.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.labelHouse.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.labelHouse.Location = new System.Drawing.Point(20, 18);
            this.labelHouse.Name = "labelHouse";
            this.labelHouse.Size = new System.Drawing.Size(260, 30);
            this.labelHouse.TabIndex = 0;
            this.labelHouse.Text = "House";

            // labelHouseListings
            this.labelHouseListings.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelHouseListings.ForeColor = System.Drawing.Color.Gray;
            this.labelHouseListings.Location = new System.Drawing.Point(22, 52);
            this.labelHouseListings.Name = "labelHouseListings";
            this.labelHouseListings.Size = new System.Drawing.Size(200, 25);
            this.labelHouseListings.TabIndex = 1;
            this.labelHouseListings.Text = "0 listings";

            // panelCondo
            this.panelCondo.BackColor = System.Drawing.Color.White;
            this.panelCondo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCondo.Controls.Add(this.labelCondoListings);
            this.panelCondo.Controls.Add(this.labelCondo);
            this.panelCondo.Location = new System.Drawing.Point(392, 185);
            this.panelCondo.Name = "panelCondo";
            this.panelCondo.Size = new System.Drawing.Size(315, 95);
            this.panelCondo.TabIndex = 4;

            // labelCondo
            this.labelCondo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.labelCondo.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.labelCondo.Location = new System.Drawing.Point(20, 18);
            this.labelCondo.Name = "labelCondo";
            this.labelCondo.Size = new System.Drawing.Size(260, 30);
            this.labelCondo.TabIndex = 0;
            this.labelCondo.Text = "Condo";

            // labelCondoListings
            this.labelCondoListings.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelCondoListings.ForeColor = System.Drawing.Color.Gray;
            this.labelCondoListings.Location = new System.Drawing.Point(22, 52);
            this.labelCondoListings.Name = "labelCondoListings";
            this.labelCondoListings.Size = new System.Drawing.Size(200, 25);
            this.labelCondoListings.TabIndex = 1;
            this.labelCondoListings.Text = "0 listings";

            // panelApartment
            this.panelApartment.BackColor = System.Drawing.Color.White;
            this.panelApartment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelApartment.Controls.Add(this.labelApartmentListings);
            this.panelApartment.Controls.Add(this.labelApartment);
            this.panelApartment.Location = new System.Drawing.Point(739, 185);
            this.panelApartment.Name = "panelApartment";
            this.panelApartment.Size = new System.Drawing.Size(315, 95);
            this.panelApartment.TabIndex = 5;

            // labelApartment
            this.labelApartment.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.labelApartment.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.labelApartment.Location = new System.Drawing.Point(20, 18);
            this.labelApartment.Name = "labelApartment";
            this.labelApartment.Size = new System.Drawing.Size(260, 30);
            this.labelApartment.TabIndex = 0;
            this.labelApartment.Text = "Apartment / Studio";

            // labelApartmentListings
            this.labelApartmentListings.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelApartmentListings.ForeColor = System.Drawing.Color.Gray;
            this.labelApartmentListings.Location = new System.Drawing.Point(22, 52);
            this.labelApartmentListings.Name = "labelApartmentListings";
            this.labelApartmentListings.Size = new System.Drawing.Size(200, 25);
            this.labelApartmentListings.TabIndex = 1;
            this.labelApartmentListings.Text = "0 listings";

            // labelFeatured
            this.labelFeatured.AutoSize = true;
            this.labelFeatured.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelFeatured.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.labelFeatured.Location = new System.Drawing.Point(40, 310);
            this.labelFeatured.Name = "labelFeatured";
            this.labelFeatured.Size = new System.Drawing.Size(261, 37);
            this.labelFeatured.TabIndex = 6;
            this.labelFeatured.Text = "Available Listings";

            // labelFeaturedSub
            this.labelFeaturedSub.AutoSize = true;
            this.labelFeaturedSub.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelFeaturedSub.ForeColor = System.Drawing.Color.Gray;
            this.labelFeaturedSub.Location = new System.Drawing.Point(45, 350);
            this.labelFeaturedSub.Name = "labelFeaturedSub";
            this.labelFeaturedSub.Size = new System.Drawing.Size(127, 19);
            this.labelFeaturedSub.TabIndex = 7;
            this.labelFeaturedSub.Text = "0 properties available";

            // propertiesPanel
            this.propertiesPanel.AutoScroll = true;
            this.propertiesPanel.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.propertiesPanel.Location = new System.Drawing.Point(40, 385);
            this.propertiesPanel.Name = "propertiesPanel";
            this.propertiesPanel.Size = new System.Drawing.Size(1020, 360);
            this.propertiesPanel.TabIndex = 8;

            // BrowseAllForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.ClientSize = new System.Drawing.Size(1100, 780);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.labelSubtitle);
            this.Controls.Add(this.panelHouse);
            this.Controls.Add(this.panelCondo);
            this.Controls.Add(this.panelApartment);
            this.Controls.Add(this.labelFeatured);
            this.Controls.Add(this.labelFeaturedSub);
            this.Controls.Add(this.propertiesPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "BrowseAllForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "QuickNest - Browse All Properties";
            this.Load += new System.EventHandler(this.BrowseAllForm_Load);

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelHouse.ResumeLayout(false);
            this.panelCondo.ResumeLayout(false);
            this.panelApartment.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

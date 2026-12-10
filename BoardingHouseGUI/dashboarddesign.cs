using System;
using System.Drawing;
using System.Windows.Forms;

namespace BoardingHouseGUI
{
    static class DashboardPage
    {
        public static void Show(Panel contentPanel)
        {
            contentPanel.Controls.Clear();
            contentPanel.BackColor = Color.FromArgb(244, 246, 242);

            // One column, stacked rows
            TableLayoutPanel page = new TableLayoutPanel();
            page.Dock = DockStyle.Fill;
            page.Padding = new Padding(40, 30, 40, 20);
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // date
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // welcome
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // subtitle
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));  // summary tiles
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // heading
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 170));  // step cards

            // Header
            Label date = new Label();
            date.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy");
            date.Font = new Font("Segoe UI Semibold", 10.5f);
            date.ForeColor = Color.FromArgb(47, 84, 65);
            date.AutoSize = true;

            Label welcome = new Label();
            welcome.Text = "Welcome to MGQ Boarding House";
            welcome.Font = new Font("Georgia", 28, FontStyle.Italic);
            welcome.ForeColor = Color.FromArgb(31, 58, 44);
            welcome.AutoSize = true;

            Label subtitle = new Label();
            subtitle.Text = "Manage your rooms, tenants and payments in one place.";
            subtitle.Font = new Font("Segoe UI", 12);
            subtitle.ForeColor = Color.FromArgb(77, 95, 85);
            subtitle.AutoSize = true;
            subtitle.Margin = new Padding(3, 3, 3, 25);

            page.Controls.Add(date, 0, 0);
            page.Controls.Add(welcome, 0, 1);
            page.Controls.Add(subtitle, 0, 2);

            // Summary tiles (replace "-" with your real numbers)
            FlowLayoutPanel stats = MakeRow();
            stats.Controls.Add(MakeStat("Rooms", "-"));
            stats.Controls.Add(MakeStat("Free beds", "-"));
            stats.Controls.Add(MakeStat("Tenants", "-"));
            page.Controls.Add(stats, 0, 3);

            // Getting started cards
            Label heading = new Label();
            heading.Text = "GETTING STARTED";
            heading.Font = new Font("Segoe UI Semibold", 9.5f);
            heading.ForeColor = Color.FromArgb(47, 84, 65);
            heading.AutoSize = true;
            page.Controls.Add(heading, 0, 4);

            FlowLayoutPanel steps = MakeRow();
            steps.Controls.Add(MakeStep("1", "Add your rooms", "Set how many beds each room has and its monthly rate.", () => AddRoomPage.Show(contentPanel)));
            steps.Controls.Add(MakeStep("2", "Add tenants", "Assign each tenant to a room that still has a free bed.", () => AddTenantPage.Show(contentPanel)));
            steps.Controls.Add(MakeStep("3", "Record payments", "Log each tenant's monthly rent and see what they still owe.", () => RecordPaymentPage.Show(contentPanel)));
            steps.Controls.Add(MakeStep("4", "Move out", "Check out a tenant when they leave to free up their bed.", () => MoveOutPage.Show(contentPanel)));
            page.Controls.Add(steps, 0, 5);

            contentPanel.Controls.Add(page);
        }

        // A row that places items side by side at their own fixed size
        static FlowLayoutPanel MakeRow()
        {
            FlowLayoutPanel row = new FlowLayoutPanel();
            row.Dock = DockStyle.Fill;
            row.WrapContents = false;
            return row;
        }

        // Summary tile: small title + big number
        static Panel MakeStat(string title, string value)
        {
            Panel tile = new Panel();
            tile.Size = new Size(260, 90);
            tile.Margin = new Padding(0, 0, 20, 0);
            tile.BackColor = Color.White;
            tile.BorderStyle = BorderStyle.FixedSingle;

            Label number = new Label();
            number.Text = value;
            number.Dock = DockStyle.Fill;
            number.Font = new Font("Segoe UI Semibold", 24);
            number.ForeColor = Color.FromArgb(31, 58, 44);
            number.Padding = new Padding(15, 0, 0, 0);

            Label name = new Label();
            name.Text = title;
            name.Dock = DockStyle.Top;
            name.Height = 40;
            name.Font = new Font("Segoe UI", 10);
            name.ForeColor = Color.FromArgb(77, 95, 85);
            name.Padding = new Padding(15, 15, 0, 0);

            tile.Controls.Add(number);
            tile.Controls.Add(name);
            return tile;
        }

        // Step card: number, title, description. Click to open that page.
        static Panel MakeStep(string number, string title, string text, Action onClick)
        {
            Panel card = new Panel();
            card.Size = new Size(260, 150);
            card.Margin = new Padding(0, 0, 20, 0);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Cursor = Cursors.Hand;

            Label desc = new Label();
            desc.Text = text;
            desc.Dock = DockStyle.Fill;
            desc.Font = new Font("Segoe UI", 10.5f);
            desc.ForeColor = Color.FromArgb(77, 95, 85);
            desc.Padding = new Padding(18, 5, 10, 0);

            Label name = new Label();
            name.Text = title;
            name.Dock = DockStyle.Top;
            name.Height = 40;
            name.Font = new Font("Georgia", 15);
            name.ForeColor = Color.FromArgb(31, 58, 44);
            name.Padding = new Padding(18, 8, 0, 0);

            Label badge = new Label();
            badge.Text = number;
            badge.Dock = DockStyle.Top;
            badge.Height = 40;
            badge.Font = new Font("Segoe UI Semibold", 11);
            badge.ForeColor = Color.White;
            badge.BackColor = Color.FromArgb(47, 84, 65);
            badge.TextAlign = ContentAlignment.MiddleLeft;
            badge.Padding = new Padding(18, 0, 0, 0);

            // Last added appears on top
            card.Controls.Add(desc);
            card.Controls.Add(name);
            card.Controls.Add(badge); 
            return card;
        }
    }
}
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

            // One column that fills the content panel, stacked rows
            TableLayoutPanel page = new TableLayoutPanel();
            page.Dock = DockStyle.Fill;
            page.Padding = new Padding(40, 30, 20, 20);   // right is 20 less because each card has a 20 gap
            page.ColumnCount = 1;
            page.RowCount = 7;
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // date
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // welcome
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // subtitle
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));  // summary tiles
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // heading
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 160));  // step cards
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // empty space at the bottom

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

            // Summary tiles: 3 equal columns (replace "-" with your real numbers)
            TableLayoutPanel stats = MakeRow(3);
            stats.Controls.Add(MakeStat("Rooms", "-"), 0, 0);
            stats.Controls.Add(MakeStat("Free beds", "-"), 1, 0);
            stats.Controls.Add(MakeStat("Tenants", "-"), 2, 0);
            stats.MaximumSize = new Size(0, 110);   // never taller than its row
            page.Controls.Add(stats, 0, 3);

            // Getting started cards: 4 equal columns
            Label heading = new Label();
            heading.Text = "GETTING STARTED";
            heading.Font = new Font("Segoe UI Semibold", 9.5f);
            heading.ForeColor = Color.FromArgb(47, 84, 65);
            heading.AutoSize = true;
            page.Controls.Add(heading, 0, 4);

            TableLayoutPanel steps = MakeRow(4);
            steps.Controls.Add(MakeStep("1", "Add your rooms", "Set how many beds each room has and its monthly rate.", () => AddRoomPage.Show(contentPanel)), 0, 0);
            steps.Controls.Add(MakeStep("2", "Add tenants", "Assign each tenant to a room that still has a free bed.", () => AddTenantPage.Show(contentPanel)), 1, 0);
            steps.Controls.Add(MakeStep("3", "Record payments", "Log each tenant's monthly rent and see what they still owe.", () => RecordPaymentPage.Show(contentPanel)), 2, 0);
            steps.Controls.Add(MakeStep("4", "Move out", "Check out a tenant when they leave to free up their bed.", () => MoveOutPage.Show(contentPanel)), 3, 0);
            steps.MaximumSize = new Size(0, 160);   // never taller than its row
            page.Controls.Add(steps, 0, 5);

            contentPanel.Controls.Add(page);
        }

        // A row with equal-width columns that fills the page width
        static TableLayoutPanel MakeRow(int columns)
        {
            TableLayoutPanel row = new TableLayoutPanel();
            row.Dock = DockStyle.Fill;
            row.Margin = new Padding(0);
            row.ColumnCount = columns;
            for (int i = 0; i < columns; i++)
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
            row.RowCount = 1;
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            return row;
        }

        // Summary tile: small title + big number
        static Panel MakeStat(string title, string value)
        {
            Panel tile = new Panel();
            tile.Dock = DockStyle.Fill;
            tile.Margin = new Padding(0, 0, 20, 20);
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
            card.Dock = DockStyle.Fill;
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

            // Make the whole card clickable
            card.Click += (s, e) => onClick();
            desc.Click += (s, e) => onClick();
            name.Click += (s, e) => onClick();
            badge.Click += (s, e) => onClick();

            return card;
        }
    }
}
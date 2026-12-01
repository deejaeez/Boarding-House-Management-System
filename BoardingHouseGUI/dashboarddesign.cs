using System;
using System.Drawing;
using System.Windows.Forms;

namespace BoardingHouseGUI
{
    static class DashboardPage
    {
        static readonly Color Dark = Color.FromArgb(52, 78, 65);
        static readonly Color Muted = Color.FromArgb(95, 110, 100);
        static readonly Color Accent = Color.FromArgb(58, 90, 64);
        static readonly Color CardColor = Color.FromArgb(240, 238, 230);
        static readonly Color CardHover = Color.FromArgb(230, 233, 223);

        public static void Show(Panel contentPanel)
        {
            contentPanel.Controls.Clear();

            // ---------- Page layout: one column, stacked rows ----------
            TableLayoutPanel page = new TableLayoutPanel();
            page.Dock = DockStyle.Fill;
            page.ColumnCount = 1;
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));        // welcome
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));        // subtitle
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));        // date
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));        // quick actions heading
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));   // cards
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));        // getting started heading
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));        // steps
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));    // filler

            // ---------- Welcome ----------
            Label welcome = new Label();
            welcome.Text = "Welcome to MGQ Boarding House";
            welcome.Font = new Font("Georgia", 26, FontStyle.Italic);
            welcome.ForeColor = Dark;
            welcome.AutoSize = true;
            welcome.Margin = new Padding(0, 0, 0, 5);

            Label subtitle = new Label();
            subtitle.Text = "Manage your rooms, tenants and payments in one place.";
            subtitle.Font = new Font("Georgia", 14);
            subtitle.ForeColor = Muted;
            subtitle.AutoSize = true;
            subtitle.Margin = new Padding(0, 0, 0, 5);

            Label date = new Label();
            date.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy");
            date.Font = new Font("Segoe UI Semibold", 11);
            date.ForeColor = Accent;
            date.AutoSize = true;
            date.Margin = new Padding(0, 0, 0, 30);

            // ---------- Quick Actions ----------
            Label quickHeading = MakeHeading("QUICK ACTIONS");

            TableLayoutPanel cards = new TableLayoutPanel();
            cards.Dock = DockStyle.Fill;
            cards.ColumnCount = 4;
            for (int i = 0; i < 4; i++)
                cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            cards.RowCount = 1;
            cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            cards.Margin = new Padding(0, 0, 0, 25);

            cards.Controls.Add(MakeCard("Add Room",
                "Register a new room and set its number of beds and monthly rate.",
                () => AddRoomPage.Show(contentPanel)), 0, 0);

            cards.Controls.Add(MakeCard("Add Tenant",
                "Assign a new tenant to a room that still has a free bed.",
                () => AddTenantPage.Show(contentPanel)), 1, 0);

            cards.Controls.Add(MakeCard("Record Payment",
                "Log a rent payment and see what a tenant still owes.",
                () => RecordPaymentPage.Show(contentPanel)), 2, 0);

            cards.Controls.Add(MakeCard("Move Out",
                "Check out a tenant and free up their bed.",
                () => MoveOutPage.Show(contentPanel)), 3, 0);

            // ---------- Getting Started ----------
            Label startHeading = MakeHeading("GETTING STARTED");

            Label steps = new Label();
            steps.Text =
                "1.   Add your rooms and set how many beds each one has.\n" +
                "2.   Add tenants and assign each one to a room.\n" +
                "3.   Record each tenant's monthly payment.\n" +
                "4.   Use Move Out when a tenant leaves to free up their bed.";
            steps.Font = new Font("Georgia", 13);
            steps.ForeColor = Dark;
            steps.AutoSize = true;
            steps.Margin = new Padding(0, 0, 0, 0);

            // ---------- Put everything on the page ----------
            page.Controls.Add(welcome, 0, 0);
            page.Controls.Add(subtitle, 0, 1);
            page.Controls.Add(date, 0, 2);
            page.Controls.Add(quickHeading, 0, 3);
            page.Controls.Add(cards, 0, 4);
            page.Controls.Add(startHeading, 0, 5);
            page.Controls.Add(steps, 0, 6);

            contentPanel.Controls.Add(page);
        }

        // Small section heading
        static Label MakeHeading(string text)
        {
            Label heading = new Label();
            heading.Text = text;
            heading.Font = new Font("Segoe UI Semibold", 10);
            heading.ForeColor = Muted;
            heading.AutoSize = true;
            heading.Margin = new Padding(0, 0, 0, 10);
            return heading;
        }

        // One clickable card
        static Panel MakeCard(string titleText, string descText, Action onClick)
        {
            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(0, 0, 20, 0);
            card.BackColor = CardColor;
            card.Cursor = Cursors.Hand;

            Label desc = new Label();
            desc.Text = descText;
            desc.Dock = DockStyle.Fill;
            desc.Font = new Font("Georgia", 11);
            desc.ForeColor = Muted;
            desc.Padding = new Padding(18, 5, 15, 10);
            desc.Cursor = Cursors.Hand;

            Label title = new Label();
            title.Text = titleText;
            title.Dock = DockStyle.Top;
            title.Height = 60;
            title.Font = new Font("Georgia", 16);
            title.ForeColor = Dark;
            title.Padding = new Padding(18, 20, 10, 0);
            title.Cursor = Cursors.Hand;

            Panel stripe = new Panel();
            stripe.Dock = DockStyle.Top;
            stripe.Height = 6;
            stripe.BackColor = Accent;

            // Add in this order so the stripe ends up on top, then the title, then the text
            card.Controls.Add(desc);
            card.Controls.Add(title);
            card.Controls.Add(stripe);

            // Click and hover work on the card and on the labels inside it
            foreach (Control c in new Control[] { card, title, desc })
            {
                c.Click += (s, e) => onClick();
                c.MouseEnter += (s, e) => card.BackColor = CardHover;
                c.MouseLeave += (s, e) => card.BackColor = CardColor;
            }

            return card;
        }
    }
}   
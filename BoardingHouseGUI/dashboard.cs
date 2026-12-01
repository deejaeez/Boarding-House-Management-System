using System;
using System.Drawing;
using System.Windows.Forms;

namespace BoardingHouseGUI
{
    class DashboardForm : Form
    {
        private Panel contentPanel = null!;
        private LoginForm loginForm;

        public DashboardForm(LoginForm login)
        {
            loginForm = login;
            FormClosed += (s, e) =>
            {
                loginForm.ClearLoginFields();
                loginForm.Show();
            };

            Text = "Boarding House Management System";
            WindowState = FormWindowState.Maximized;
            BackColor = Color.FromArgb(218, 215, 205);
            Font = new Font("Georgia", 12);

            // ---------- Header ----------
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 170;
            header.BackColor = Color.FromArgb(52, 78, 65);

            Label title = new Label();
            title.Text = "MGQ Boarding House";
            title.Dock = DockStyle.Left;
            title.Width = 650;
            title.Padding = new Padding(40, 0, 0, 0);
            title.Font = new Font("Georgia", 30, FontStyle.Italic);
            title.ForeColor = Color.White;
            title.TextAlign = ContentAlignment.MiddleLeft;

            header.Controls.Add(title);

            // ---------- Sidebar ----------
            Panel sidebar = new Panel();
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 330;
            sidebar.BackColor = Color.FromArgb(38, 61, 51);

            // ---------- Sidebar Button Layout ----------
            FlowLayoutPanel buttonBar = new FlowLayoutPanel();
            buttonBar.Dock = DockStyle.Fill;
            buttonBar.FlowDirection = FlowDirection.TopDown;
            buttonBar.WrapContents = false;
            buttonBar.Padding = new Padding(20, 25, 20, 0);
            buttonBar.AutoScroll = true;
            buttonBar.BackColor = Color.FromArgb(38, 61, 51);

            // ---------- Main Menu Title ----------
            Label mainMenuTitle = new Label();
            mainMenuTitle.Text = "MAIN MENU";
            mainMenuTitle.Size = new Size(290, 50);
            mainMenuTitle.Margin = new Padding(0, 0, 0, 10);
            mainMenuTitle.Font = new Font("Segoe UI Semibold", 12);
            mainMenuTitle.ForeColor = Color.FromArgb(190, 205, 193);
            mainMenuTitle.TextAlign = ContentAlignment.MiddleLeft;

            // ---------- Dashboard Button ----------
            Button btnDashboard = new Button();
            btnDashboard.Text = "Dashboard";
            btnDashboard.Size = new Size(290, 85);
            btnDashboard.Margin = new Padding(0, 0, 0, 15);
            btnDashboard.Font = new Font("Georgia", 17);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.BackColor = Color.FromArgb(82, 109, 91);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Cursor = Cursors.Hand;

            // ---------- Add Room Button ----------
            Button btnAddRoom = new Button();
            btnAddRoom.Text = "Add Room";
            btnAddRoom.Size = new Size(290, 85);
            btnAddRoom.Margin = new Padding(0, 0, 0, 15);
            btnAddRoom.Font = new Font("Georgia", 17);
            btnAddRoom.FlatStyle = FlatStyle.Flat;
            btnAddRoom.FlatAppearance.BorderSize = 0;
            btnAddRoom.BackColor = Color.FromArgb(58, 90, 64);
            btnAddRoom.ForeColor = Color.White;
            btnAddRoom.Cursor = Cursors.Hand;

            // ---------- Add Tenant Button ----------
            Button btnAddTenant = new Button();
            btnAddTenant.Text = "Add Tenant";
            btnAddTenant.Size = new Size(290, 85);
            btnAddTenant.Margin = new Padding(0, 0, 0, 15);
            btnAddTenant.Font = new Font("Georgia", 17);
            btnAddTenant.FlatStyle = FlatStyle.Flat;
            btnAddTenant.FlatAppearance.BorderSize = 0;
            btnAddTenant.BackColor = Color.FromArgb(58, 90, 64);
            btnAddTenant.ForeColor = Color.White;
            btnAddTenant.Cursor = Cursors.Hand;

            // ---------- Record Payment Button ----------
            Button btnPayment = new Button();
            btnPayment.Text = "Record Payment";
            btnPayment.Size = new Size(290, 85);
            btnPayment.Margin = new Padding(0, 0, 0, 15);
            btnPayment.Font = new Font("Georgia", 17);
            btnPayment.FlatStyle = FlatStyle.Flat;
            btnPayment.FlatAppearance.BorderSize = 0;
            btnPayment.BackColor = Color.FromArgb(58, 90, 64);
            btnPayment.ForeColor = Color.White;
            btnPayment.Cursor = Cursors.Hand;

            // ---------- Move Out Button ----------
            Button btnMoveOut = new Button();
            btnMoveOut.Text = "Move Out";
            btnMoveOut.Size = new Size(290, 85);
            btnMoveOut.Margin = new Padding(0, 0, 0, 15);
            btnMoveOut.Font = new Font("Georgia", 17);
            btnMoveOut.FlatStyle = FlatStyle.Flat;
            btnMoveOut.FlatAppearance.BorderSize = 0;
            btnMoveOut.BackColor = Color.FromArgb(58, 90, 64);
            btnMoveOut.ForeColor = Color.White;
            btnMoveOut.Cursor = Cursors.Hand;

            // ---------- Button Clicks ----------
            btnDashboard.Click += (s, e) => DashboardPage.Show(contentPanel);
            btnAddRoom.Click += (s, e) => AddRoomPage.Show(contentPanel);
            btnAddTenant.Click += (s, e) => AddTenantPage.Show(contentPanel);
            btnPayment.Click += (s, e) => RecordPaymentPage.Show(contentPanel);
            btnMoveOut.Click += (s, e) => MoveOutPage.Show(contentPanel);

            // ---------- Add Buttons to Sidebar ----------
            buttonBar.Controls.Add(mainMenuTitle);
            buttonBar.Controls.Add(btnDashboard);
            buttonBar.Controls.Add(btnAddRoom);
            buttonBar.Controls.Add(btnAddTenant);
            buttonBar.Controls.Add(btnPayment);
            buttonBar.Controls.Add(btnMoveOut);

            // ---------- Logout Button ----------
            Panel logoutPanel = new Panel();
            logoutPanel.Dock = DockStyle.Bottom;
            logoutPanel.Height = 115;
            logoutPanel.Padding = new Padding(20, 15, 20, 25);
            logoutPanel.BackColor = Color.FromArgb(38, 61, 51);

            Button btnLogout = new Button();
            btnLogout.Text = "Logout";
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.Font = new Font("Georgia", 17);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderColor = Color.FromArgb(163, 177, 138);
            btnLogout.FlatAppearance.BorderSize = 1;
            btnLogout.BackColor = Color.FromArgb(218, 215, 205);
            btnLogout.ForeColor = Color.FromArgb(52, 78, 65);
            btnLogout.Cursor = Cursors.Hand;

            btnLogout.Click += (s, e) =>
            {
                DialogResult answer = MessageBox.Show(
                    "Are you sure you want to log out?",
                    "Log Out",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (answer == DialogResult.Yes)
                {
                    Close();
                }
            };

            logoutPanel.Controls.Add(btnLogout);

            sidebar.Controls.Add(buttonBar);
            sidebar.Controls.Add(logoutPanel);

            // ---------- Main Content Panel ----------
            contentPanel = new Panel();
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Padding = new Padding(30);

            DashboardPage.Show(contentPanel);

            // ---------- Main Layout ----------
            Panel mainLayout = new Panel();
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Controls.Add(contentPanel);
            mainLayout.Controls.Add(sidebar);

            // ---------- Add to Form ----------
            Controls.Add(mainLayout);
            Controls.Add(header);
        }
    }
}

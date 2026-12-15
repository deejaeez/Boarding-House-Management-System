
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BoardingHouseGUI
{
    static class AddTenantPage
    {
        public static void Show(Panel contentPanel)
        {
            contentPanel.Controls.Clear();
            contentPanel.BackColor = Color.FromArgb(243, 246, 244);

            TenantRepository repository = new TenantRepository();

            // ---------- Root layout ----------
            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 2;
            root.Padding = new Padding(40, 30, 40, 30);
            root.BackColor = Color.FromArgb(243, 246, 244);
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // ---------- Header ----------
            FlowLayoutPanel header = new FlowLayoutPanel();
            header.Dock = DockStyle.Fill;
            header.FlowDirection = FlowDirection.TopDown;
            header.WrapContents = false;
            header.AutoSize = true;
            header.Margin = new Padding(0, 0, 0, 20);

            Label title = new Label();
            title.Text = "Add Tenant";
            title.Font = new Font("Georgia", 26, FontStyle.Italic);
            title.ForeColor = Color.FromArgb(52, 78, 65);
            title.AutoSize = true;
            title.Margin = new Padding(0);

            Label subtitle = new Label();
            subtitle.Text = "Register a new tenant and assign them to a room with a free bed.";
            subtitle.Font = new Font("Segoe UI", 10.5f);
            subtitle.ForeColor = Color.FromArgb(115, 130, 122);
            subtitle.AutoSize = true;
            subtitle.Margin = new Padding(2, 2, 0, 0);

            header.Controls.Add(title);
            header.Controls.Add(subtitle);

            // ---------- Body ----------
            TableLayoutPanel body = new TableLayoutPanel();
            body.Dock = DockStyle.Fill;
            body.ColumnCount = 2;
            body.RowCount = 1;
            body.BackColor = Color.FromArgb(243, 246, 244);
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // ---------- Form card ----------
            Panel formCard = MakeCard();
            formCard.Margin = new Padding(0, 0, 14, 0);
            formCard.AutoScroll = true;

            TableLayoutPanel form = new TableLayoutPanel();
            form.Dock = DockStyle.Top;
            form.AutoSize = true;
            form.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            form.ColumnCount = 1;
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            form.BackColor = Color.White;

            Label formTitle = new Label();
            formTitle.Text = "New Tenant";
            formTitle.Font = new Font("Georgia", 16, FontStyle.Italic);
            formTitle.ForeColor = Color.FromArgb(52, 78, 65);
            formTitle.AutoSize = true;
            formTitle.Margin = new Padding(0, 0, 0, 4);

            // Full Name
            TextBox txtName = new TextBox();
            txtName.Font = new Font("Segoe UI", 12);
            txtName.Dock = DockStyle.Fill;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.PlaceholderText = "e.g. Juan Dela Cruz";
            txtName.Margin = new Padding(0);

            // Contact Number
            TextBox txtContact = new TextBox();
            txtContact.Font = new Font("Segoe UI", 12);
            txtContact.Dock = DockStyle.Fill;
            txtContact.BorderStyle = BorderStyle.FixedSingle;
            txtContact.PlaceholderText = "e.g. 09123456789";
            txtContact.Margin = new Padding(0);

            // Room
            ComboBox cboRoom = new ComboBox();
            cboRoom.Font = new Font("Segoe UI", 12);
            cboRoom.Dock = DockStyle.Fill;
            cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoom.Margin = new Padding(0);

            LoadRoomChoices(cboRoom, repository);

            // Monthly Rent
            NumericUpDown numRent = new NumericUpDown();
            numRent.Font = new Font("Segoe UI", 12);
            numRent.Dock = DockStyle.Fill;
            numRent.Maximum = 1000000;
            numRent.DecimalPlaces = 2;
            numRent.Increment = 100;
            numRent.ThousandsSeparator = true;
            numRent.Margin = new Padding(0);

            cboRoom.SelectedIndexChanged += (s, e) =>
            {
                Room selected = cboRoom.SelectedItem as Room;

                if (selected != null)
                    numRent.Value = Math.Min(numRent.Maximum, selected.Rate);
            };

            // Move-in Date
            DateTimePicker dtpMoveIn = new DateTimePicker();
            dtpMoveIn.Font = new Font("Segoe UI", 12);
            dtpMoveIn.Dock = DockStyle.Fill;
            dtpMoveIn.Format = DateTimePickerFormat.Short;
            dtpMoveIn.Margin = new Padding(0);

            // Save Button
            Button btnSave = new Button();
            btnSave.Text = "Save Tenant";
            btnSave.Font = new Font("Segoe UI Semibold", 11);
            btnSave.AutoSize = false;
            btnSave.Size = new Size(180, 44);
            btnSave.Margin = new Padding(0, 0, 10, 0);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.BackColor = Color.FromArgb(52, 78, 65);
            btnSave.ForeColor = Color.White;
            btnSave.Cursor = Cursors.Hand;

            FlowLayoutPanel formButtons = new FlowLayoutPanel();
            formButtons.Dock = DockStyle.Fill;
            formButtons.AutoSize = false;
            formButtons.WrapContents = false;
            formButtons.FlowDirection = FlowDirection.RightToLeft;
            formButtons.Margin = new Padding(0, 14, 0, 0);
            formButtons.BackColor = Color.White;
            formButtons.Controls.Add(btnSave);

            form.Controls.Add(formTitle);
            form.Controls.Add(FieldLabel("Full Name"));
            form.Controls.Add(txtName);
            form.Controls.Add(FieldLabel("Contact Number"));
            form.Controls.Add(txtContact);
            form.Controls.Add(FieldLabel("Room"));
            form.Controls.Add(cboRoom);

            if (cboRoom.Items.Count == 0)
            {
                Label noRooms = new Label();
                noRooms.Text = "No rooms with a free bed. Add a room first.";
                noRooms.Font = new Font("Segoe UI", 9.5f);
                noRooms.ForeColor = Color.FromArgb(185, 60, 60);
                noRooms.AutoSize = true;
                noRooms.Margin = new Padding(0, 6, 0, 0);
                form.Controls.Add(noRooms);
            }

            form.Controls.Add(FieldLabel("Monthly Rent (₱)"));
            form.Controls.Add(numRent);
            form.Controls.Add(FieldLabel("Move-in Date"));
            form.Controls.Add(dtpMoveIn);

            TableLayoutPanel formCardLayout = new TableLayoutPanel();
            formCardLayout.Dock = DockStyle.Fill;
            formCardLayout.ColumnCount = 1;
            formCardLayout.RowCount = 2;
            formCardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            formCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            formCardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            formCardLayout.BackColor = Color.White;
            formCardLayout.Controls.Add(form, 0, 0);
            formCardLayout.Controls.Add(formButtons, 0, 1);
            formCard.Controls.Add(formCardLayout);

            // ---------- List card ----------
            Panel listCard = MakeCard();
            listCard.Margin = new Padding(14, 0, 0, 0);

            TableLayoutPanel listLayout = new TableLayoutPanel();
            listLayout.Dock = DockStyle.Fill;
            listLayout.ColumnCount = 1;
            listLayout.RowCount = 3;
            listLayout.BackColor = Color.White;
            listLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            listLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            listLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));

            TableLayoutPanel listHeader = new TableLayoutPanel();
            listHeader.Dock = DockStyle.Fill;
            listHeader.AutoSize = true;
            listHeader.ColumnCount = 1;
            listHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            listHeader.Margin = new Padding(0, 0, 0, 12);
            listHeader.BackColor = Color.White;

            Label listTitle = new Label();
            listTitle.Text = "Current Tenants";
            listTitle.Font = new Font("Georgia", 16, FontStyle.Italic);
            listTitle.ForeColor = Color.FromArgb(52, 78, 65);
            listTitle.AutoSize = true;
            listTitle.Margin = new Padding(0);

            listHeader.Controls.Add(listTitle, 0, 0);

            ListView lstTenants = new ListView();
            lstTenants.Dock = DockStyle.Fill;
            lstTenants.View = View.Details;
            lstTenants.FullRowSelect = true;
            lstTenants.MultiSelect = false;
            lstTenants.HideSelection = false;
            lstTenants.BorderStyle = BorderStyle.None;
            lstTenants.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lstTenants.Font = new Font("Segoe UI", 11);
            lstTenants.BackColor = Color.White;
            lstTenants.Margin = new Padding(0);

            lstTenants.Columns.Add("Tenant", 200);
            lstTenants.Columns.Add("Room", 120);
            lstTenants.Columns.Add("Contact", 160);
            lstTenants.Columns.Add("Monthly Rent", 160);
            lstTenants.Columns.Add("Move-in", 160);

            Button btnDelete = OutlineButton("Delete", Color.FromArgb(185, 60, 60), 160);
            btnDelete.Height = 44;

            FlowLayoutPanel listButtons = new FlowLayoutPanel();
            listButtons.Dock = DockStyle.Fill;
            listButtons.AutoSize = false;
            listButtons.WrapContents = false;
            listButtons.FlowDirection = FlowDirection.RightToLeft;
            listButtons.Margin = new Padding(0, 14, 0, 0);
            listButtons.BackColor = Color.White;
            listButtons.Controls.Add(btnDelete);

            listLayout.Controls.Add(listHeader, 0, 0);
            listLayout.Controls.Add(lstTenants, 0, 1);
            listLayout.Controls.Add(listButtons, 0, 2);
            listCard.Controls.Add(listLayout);

            LoadTenants(lstTenants, repository);

            // ---------- Delete tenant ----------
            btnDelete.Click += (s, e) =>
            {
                if (lstTenants.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Please select a tenant from the list first.");
                    return;
                }

                Tenant selectedTenant =
                    (Tenant)lstTenants.SelectedItems[0].Tag;

                DialogResult answer = MessageBox.Show(
                    "Are you sure you want to delete " + selectedTenant.Name + "?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (answer != DialogResult.Yes) return;

                try
                {
                    repository.Deactivate(selectedTenant.Id);

                    LoadTenants(lstTenants, repository);
                    LoadRoomChoices(cboRoom, repository);

                    MessageBox.Show("Tenant deleted.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            };

            // ---------- Save tenant ----------
            btnSave.Click += (s, e) =>
            {
                Room room = cboRoom.SelectedItem as Room;

                if (txtName.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter the tenant's name.");
                    return;
                }

                if (txtContact.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter a contact number.");
                    return;
                }

                if (room == null)
                {
                    MessageBox.Show("Please select a room.");
                    return;
                }

                try
                {
                    Tenant tenant = new Tenant();

                    tenant.Name = txtName.Text.Trim();
                    tenant.Contact = txtContact.Text.Trim();
                    tenant.RoomId = room.Id;
                    tenant.MoveIn = dtpMoveIn.Value.Date;
                    tenant.Rent = numRent.Value;

                    repository.Add(tenant);

                    MessageBox.Show("Tenant added to Room " + room.Number + ".");

                    Show(contentPanel);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            };

            // ---------- Assemble ----------
            body.Controls.Add(formCard, 0, 0);
            body.Controls.Add(listCard, 1, 0);

            root.Controls.Add(header, 0, 0);
            root.Controls.Add(body, 0, 1);

            contentPanel.Controls.Add(root);
        }

        // ---------- Helpers ----------
        static Panel MakeCard()
        {
            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.BackColor = Color.White;
            card.Padding = new Padding(28);

            card.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Color.FromArgb(222, 229, 225)))
                {
                    e.Graphics.DrawRectangle(
                        pen, 0, 0, card.Width - 1, card.Height - 1);
                }
            };

            return card;
        }

        static Label FieldLabel(string text)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI Semibold", 10);
            lbl.ForeColor = Color.FromArgb(52, 78, 65);
            lbl.Margin = new Padding(0, 18, 0, 6);

            return lbl;
        }

        static Button OutlineButton(string text, Color accent, int width)
        {
            Button b = new Button();
            b.Text = text;
            b.Font = new Font("Segoe UI Semibold", 10.5f);
            b.AutoSize = false;
            b.Size = new Size(width, 40);
            b.Margin = new Padding(0, 0, 10, 0);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = accent;
            b.BackColor = Color.White;
            b.ForeColor = accent;
            b.Cursor = Cursors.Hand;

            return b;
        }

        // Load available rooms into the ComboBox
        static void LoadRoomChoices(ComboBox cbo, TenantRepository repository)
        {
            cbo.Items.Clear();

            try
            {
                List<Room> rooms = repository.GetAvailableRooms();

                foreach (Room room in rooms)
                {
                    cbo.Items.Add(room);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        // Load active tenants into the ListView
        static void LoadTenants(ListView list, TenantRepository repository)
        {
            list.Items.Clear();

            try
            {
                List<Tenant> tenants = repository.GetActive();

                foreach (Tenant tenant in tenants)
                {
                    ListViewItem item = new ListViewItem(tenant.Name);
                    item.Tag = tenant;

                    item.SubItems.Add("Room " + tenant.RoomNumber);
                    item.SubItems.Add(tenant.Contact);
                    item.SubItems.Add("₱" + tenant.Rent.ToString("N2"));
                    item.SubItems.Add(tenant.MoveIn.ToString("MMM dd, yyyy"));

                    list.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BoardingHouseGUI
{
    static class RecordPaymentPage
    {
        static readonly Color Green      = Color.FromArgb(52, 78, 65);
        static readonly Color GreenHover = Color.FromArgb(72, 104, 88);
        static readonly Color GreenSoft  = Color.FromArgb(233, 240, 236);
        static readonly Color PageBg     = Color.FromArgb(243, 246, 244);
        static readonly Color CardBorder = Color.FromArgb(222, 229, 225);
        static readonly Color Muted      = Color.FromArgb(115, 130, 122);
        static readonly Color Danger     = Color.FromArgb(185, 60, 60);
        static readonly Color DangerSoft = Color.FromArgb(251, 235, 235);

        // Dropdown item: holds the tenant details we need
        class TenantItem
        {
            public int Id;
            public string Name, Room;
            public decimal Rent;
            public DateTime MoveIn;

            public override string ToString() { return Name + "  (Room " + Room + ")"; }
        }

        // Stored in each ListView row so we know which payment is selected
        class PaymentRow
        {
            public int Id, TenantId;
            public decimal Amount;
            public DateTime PaidDate, Month;
            public string Method;
        }

        // Where a tenant stands for one month, including advance payments from earlier months
        class MonthStatus
        {
            public decimal Paid, CreditIn, Balance, CreditOut;
        }

        public static void Show(Panel contentPanel)
        {
            contentPanel.Controls.Clear();
            contentPanel.BackColor = PageBg;

            PaymentRow editing = null;     // null = adding, otherwise the payment being edited
            bool loading = false;          // stops the events while we fill the form by code
            MonthStatus status = null;     // balance details for the tenant + month on the form

            // ---------- Root layout ----------
            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 2;
            root.Padding = new Padding(40, 30, 40, 30);
            root.BackColor = PageBg;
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

            Label subtitle = new Label();
            subtitle.Text = "Log, edit, or remove a tenant's rent payment and keep track of the latest transactions.";
            subtitle.Font = new Font("Segoe UI", 10.5f);
            subtitle.ForeColor = Muted;
            subtitle.AutoSize = true;
            subtitle.Margin = new Padding(2, 2, 0, 0);

            header.Controls.Add(TitleLabel("Record Payment", 26));
            header.Controls.Add(subtitle);

            // ---------- Body: form card (left) + list card (right) ----------
            TableLayoutPanel body = new TableLayoutPanel();
            body.Dock = DockStyle.Fill;
            body.ColumnCount = 2;
            body.RowCount = 1;
            body.BackColor = PageBg;
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // ===== Form card =====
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

            Label formTitle = TitleLabel("New Payment", 16);
            formTitle.Margin = new Padding(0, 0, 0, 4);

            ComboBox cboTenant = Input(new ComboBox());
            cboTenant.DropDownStyle = ComboBoxStyle.DropDownList;
            LoadTenantChoices(cboTenant, 0);

            DateTimePicker dtpMonth = Input(new DateTimePicker());
            dtpMonth.Format = DateTimePickerFormat.Custom;
            dtpMonth.CustomFormat = "MMMM yyyy";
            dtpMonth.ShowUpDown = true;

            // Rent / Paid / Balance box
            Label lblBalance = new Label();
            lblBalance.Dock = DockStyle.Fill;
            lblBalance.AutoSize = true;
            lblBalance.Font = new Font("Segoe UI Semibold", 10.5f);
            lblBalance.ForeColor = Green;
            lblBalance.BackColor = GreenSoft;
            lblBalance.Padding = new Padding(14, 10, 14, 10);
            lblBalance.Margin = new Padding(0, 14, 0, 0);
            lblBalance.Visible = false;

            NumericUpDown numAmount = Input(new NumericUpDown());
            numAmount.Maximum = 1000000;
            numAmount.DecimalPlaces = 2;
            numAmount.Increment = 100;
            numAmount.ThousandsSeparator = true;

            ComboBox cboMethod = Input(new ComboBox());
            cboMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMethod.Items.AddRange(new object[] { "Cash", "GCash", "Bank Transfer" });
            cboMethod.SelectedIndex = 0;

            DateTimePicker dtpPaid = Input(new DateTimePicker());
            dtpPaid.Format = DateTimePickerFormat.Short;

            // Buttons (Update and Cancel only show while editing)
            Button btnSave = FilledButton("Save Payment");
            Button btnUpdate = FilledButton("Update Payment");
            btnUpdate.Visible = false;

            Button btnCancel = OutlineButton("Cancel", Muted, PageBg, 110);
            btnCancel.Height = 44;
            btnCancel.Margin = new Padding(0);
            btnCancel.Visible = false;

            FlowLayoutPanel formButtons = new FlowLayoutPanel();
            formButtons.AutoSize = true;
            formButtons.WrapContents = false;
            formButtons.FlowDirection = FlowDirection.LeftToRight;
            formButtons.Anchor = AnchorStyles.Left;
            formButtons.Margin = new Padding(0, 20, 0, 0);
            formButtons.BackColor = Color.White;
            formButtons.Controls.AddRange(new Control[] { btnSave, btnUpdate, btnCancel });

            form.Controls.AddRange(new Control[] { formTitle, FieldLabel("Tenant"), cboTenant });

            // Hint when there are no active tenants
            if (cboTenant.Items.Count == 0)
            {
                Label noTenants = new Label();
                noTenants.Text = "No active tenants yet. Add a tenant first.";
                noTenants.Font = new Font("Segoe UI", 9.5f);
                noTenants.ForeColor = Danger;
                noTenants.AutoSize = true;
                noTenants.Margin = new Padding(0, 6, 0, 0);
                form.Controls.Add(noTenants);
            }

            form.Controls.AddRange(new Control[] {
                FieldLabel("Payment for Month"), dtpMonth, lblBalance,
                FieldLabel("Amount (₱)"), numAmount,
                FieldLabel("Payment Method"), cboMethod,
                FieldLabel("Date Paid"), dtpPaid,
                formButtons });

            formCard.Controls.Add(form);

            // ===== List card =====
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
            listLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            TableLayoutPanel listHeader = new TableLayoutPanel();
            listHeader.Dock = DockStyle.Fill;
            listHeader.AutoSize = true;
            listHeader.ColumnCount = 2;
            listHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            listHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            listHeader.Margin = new Padding(0, 0, 0, 12);
            listHeader.BackColor = Color.White;

            Label lblCount = new Label();
            lblCount.Font = new Font("Segoe UI", 10.5f);
            lblCount.ForeColor = Muted;
            lblCount.AutoSize = true;
            lblCount.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            lblCount.Margin = new Padding(0, 0, 0, 3);

            listHeader.Controls.Add(TitleLabel("Recent Payments", 16), 0, 0);
            listHeader.Controls.Add(lblCount, 1, 0);

            ListView lstRecent = new ListView();
            lstRecent.Dock = DockStyle.Fill;
            lstRecent.View = View.Details;
            lstRecent.FullRowSelect = true;
            lstRecent.MultiSelect = false;
            lstRecent.HideSelection = false;
            lstRecent.BorderStyle = BorderStyle.None;
            lstRecent.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lstRecent.Font = new Font("Segoe UI", 11);
            lstRecent.BackColor = Color.White;
            lstRecent.Margin = new Padding(0);

            // Trick to make rows taller
            ImageList rowHeight = new ImageList();
            rowHeight.ImageSize = new Size(1, 42);
            lstRecent.SmallImageList = rowHeight;

            foreach (string col in new string[] { "Date", "Tenant", "Amount", "For Month", "Method" })
                lstRecent.Columns.Add(col, 120);

            // Make the columns stretch with the window
            lstRecent.Resize += (s, e) =>
            {
                int w = lstRecent.ClientSize.Width;
                if (w <= 0) return;

                double[] share = { 0.20, 0.28, 0.18, 0.18 };
                int used = 0;
                for (int i = 0; i < 4; i++)
                {
                    lstRecent.Columns[i].Width = (int)(w * share[i]);
                    used += lstRecent.Columns[i].Width;
                }
                lstRecent.Columns[4].Width = w - used - 2;
            };

            Button btnEdit = OutlineButton("Edit Selected", Green, GreenSoft, 150);
            Button btnDelete = OutlineButton("Delete Selected", Danger, DangerSoft, 160);

            FlowLayoutPanel listButtons = new FlowLayoutPanel();
            listButtons.Dock = DockStyle.Fill;
            listButtons.AutoSize = true;
            listButtons.WrapContents = false;
            listButtons.FlowDirection = FlowDirection.LeftToRight;
            listButtons.Margin = new Padding(0, 14, 0, 0);
            listButtons.BackColor = Color.White;
            listButtons.Controls.AddRange(new Control[] { btnEdit, btnDelete });

            listLayout.Controls.Add(listHeader, 0, 0);
            listLayout.Controls.Add(lstRecent, 0, 1);
            listLayout.Controls.Add(listButtons, 0, 2);
            listCard.Controls.Add(listLayout);

            LoadRecent(lstRecent, lblCount);

            // ---------- Balance box ----------
            // Draws the box from the saved status + whatever amount is typed right now
            void ShowBalanceBox()
            {
                TenantItem tenant = cboTenant.SelectedItem as TenantItem;
                if (tenant == null || status == null)
                {
                    lblBalance.Text = "";
                    lblBalance.Visible = false;
                    return;
                }

                DateTime month = new DateTime(dtpMonth.Value.Year, dtpMonth.Value.Month, 1);

                string text = "Rent:  ₱" + tenant.Rent.ToString("N2") + "\n" +
                              (editing == null ? "Paid this month:  " : "Paid (other payments):  ") +
                              "₱" + status.Paid.ToString("N2") + "\n";

                if (status.CreditIn > 0)
                    text += "Advance from earlier months:  ₱" + status.CreditIn.ToString("N2") + "\n";

                text += "Balance:  ₱" + status.Balance.ToString("N2");

                // Live preview of what this amount will do
                if (numAmount.Value > 0)
                {
                    decimal after = status.Balance - numAmount.Value;

                    if (after > 0)
                        text += "\n\nAfter this payment:  ₱" + after.ToString("N2") + " still due";
                    else if (after == 0)
                        text += "\n\nAfter this payment:  fully paid";
                    else
                        text += "\n\nAfter this payment:  ₱" + (-after).ToString("N2") +
                                " advance credited to " + month.AddMonths(1).ToString("MMMM yyyy");
                }

                lblBalance.Text = text;
                lblBalance.Visible = true;
            }

            // Reads the saved payments, then refreshes the box
            // setAmount = also pre-fill the Amount field with the balance (only when adding)
            void UpdateBalance(bool setAmount)
            {
                TenantItem tenant = cboTenant.SelectedItem as TenantItem;
                if (tenant == null)
                {
                    status = null;
                    ShowBalanceBox();
                    return;
                }

                DateTime month = new DateTime(dtpMonth.Value.Year, dtpMonth.Value.Month, 1);
                status = GetMonthStatus(tenant, month, editing == null ? 0 : editing.Id);

                if (setAmount)
                {
                    bool before = loading;
                    loading = true;                // don't trigger the preview twice
                    numAmount.Value = Math.Min(numAmount.Maximum, status.Balance);
                    loading = before;
                }

                ShowBalanceBox();
            }

            cboTenant.SelectedIndexChanged += (s, e) => { if (!loading) UpdateBalance(editing == null); };
            dtpMonth.ValueChanged += (s, e) => { if (!loading) UpdateBalance(editing == null); };
            numAmount.ValueChanged += (s, e) => { if (!loading) ShowBalanceBox(); };

            // ---------- Mode switching (add <-> edit) ----------
            void ExitEditMode()
            {
                editing = null;
                loading = true;

                formTitle.Text = "New Payment";
                btnSave.Visible = true;
                btnUpdate.Visible = false;
                btnCancel.Visible = false;

                LoadTenantChoices(cboTenant, 0);
                cboTenant.SelectedIndex = -1;
                cboTenant.Enabled = true;

                dtpMonth.Value = DateTime.Today;
                dtpPaid.Value = DateTime.Today;
                numAmount.Value = 0;
                cboMethod.SelectedIndex = 0;

                loading = false;
                UpdateBalance(false);
                lstRecent.SelectedItems.Clear();
            }

            void StartEdit()
            {
                if (lstRecent.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Please select a payment from the list first.");
                    return;
                }

                PaymentRow p = (PaymentRow)lstRecent.SelectedItems[0].Tag;

                editing = p;
                loading = true;

                formTitle.Text = "Edit Payment";
                btnSave.Visible = false;
                btnUpdate.Visible = true;
                btnCancel.Visible = true;

                // Active tenants + this payment's tenant (even if they have moved out)
                LoadTenantChoices(cboTenant, p.TenantId);
                foreach (TenantItem t in cboTenant.Items)
                    if (t.Id == p.TenantId) cboTenant.SelectedItem = t;
                cboTenant.Enabled = false;      // a payment stays with its tenant

                dtpMonth.Value = ClampDate(dtpMonth, p.Month);
                dtpPaid.Value = ClampDate(dtpPaid, p.PaidDate);
                numAmount.Value = Math.Max(numAmount.Minimum, Math.Min(numAmount.Maximum, p.Amount));

                int idx = cboMethod.Items.IndexOf(p.Method);
                if (idx < 0) idx = cboMethod.Items.Add(p.Method);
                cboMethod.SelectedIndex = idx;

                loading = false;
                UpdateBalance(false);
                numAmount.Focus();
            }

            // Checks the form before saving or updating. skipId = the payment being edited (0 when adding).
            bool InputIsOk(TenantItem tenant, DateTime month, int skipId)
            {
                if (tenant == null)
                {
                    MessageBox.Show("Please select a tenant.");
                    return false;
                }
                if (numAmount.Value <= 0)
                {
                    MessageBox.Show("Amount must be greater than 0.");
                    return false;
                }
                return ConfirmAdvance(numAmount.Value, GetMonthStatus(tenant, month, skipId), month);
            }

            btnEdit.Click += (s, e) => StartEdit();
            lstRecent.DoubleClick += (s, e) => StartEdit();
            btnCancel.Click += (s, e) => ExitEditMode();

            // ---------- Delete ----------
            btnDelete.Click += (s, e) =>
            {
                if (lstRecent.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Please select a payment from the list first.");
                    return;
                }

                ListViewItem row = lstRecent.SelectedItems[0];
                PaymentRow p = (PaymentRow)row.Tag;

                DialogResult answer = MessageBox.Show(
                    "Delete the " + row.SubItems[2].Text + " payment from " + row.SubItems[1].Text +
                    " (" + row.SubItems[3].Text + ")? This cannot be undone.",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (answer != DialogResult.Yes) return;

                try
                {
                    Execute("DELETE FROM payments WHERE payment_id = @p0", p.Id);

                    if (editing != null && editing.Id == p.Id)
                        ExitEditMode();

                    LoadRecent(lstRecent, lblCount);
                    UpdateBalance(false);      // refresh the balance box without touching the Amount
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            };

            // ---------- Save (new payment) ----------
            btnSave.Click += (s, e) =>
            {
                TenantItem tenant = cboTenant.SelectedItem as TenantItem;
                DateTime month = new DateTime(dtpMonth.Value.Year, dtpMonth.Value.Month, 1);

                if (!InputIsOk(tenant, month, 0)) return;

                try
                {
                    Execute("INSERT INTO payments (tenant_id, amount, payment_date, month_covered, method) " +
                            "VALUES (@p0, @p1, @p2, @p3, @p4)",
                            tenant.Id, numAmount.Value, dtpPaid.Value.Date, month, cboMethod.Text);

                    // Tell the user if an advance was credited forward
                    MonthStatus after = GetMonthStatus(tenant, month, 0);
                    string message = "Payment recorded for " + tenant.Name + ".";

                    if (after.CreditOut > 0)
                        message += "\n\n₱" + after.CreditOut.ToString("N2") +
                                   " advance will be applied to " + month.AddMonths(1).ToString("MMMM yyyy") + ".";

                    MessageBox.Show(message);

                    Show(contentPanel);        // reload the page so everything refreshes
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            };

            // ---------- Update (existing payment) ----------
            btnUpdate.Click += (s, e) =>
            {
                if (editing == null) return;

                TenantItem tenant = cboTenant.SelectedItem as TenantItem;
                DateTime month = new DateTime(dtpMonth.Value.Year, dtpMonth.Value.Month, 1);

                // Balance is worked out without this payment, so the check is fair
                if (!InputIsOk(tenant, month, editing.Id)) return;

                try
                {
                    Execute("UPDATE payments SET amount = @p0, payment_date = @p1, " +
                            "month_covered = @p2, method = @p3 WHERE payment_id = @p4",
                            numAmount.Value, dtpPaid.Value.Date, month, cboMethod.Text, editing.Id);

                    MessageBox.Show("Payment updated.");

                    ExitEditMode();
                    LoadRecent(lstRecent, lblCount);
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
                using (Pen pen = new Pen(CardBorder))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
            return card;
        }

        static Label TitleLabel(string text, float size)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Georgia", size, FontStyle.Italic);
            lbl.ForeColor = Green;
            lbl.AutoSize = true;
            lbl.Margin = new Padding(0);
            return lbl;
        }

        static Label FieldLabel(string text)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI Semibold", 10);
            lbl.ForeColor = Green;
            lbl.Margin = new Padding(0, 14, 0, 6);
            return lbl;
        }

        // Common look for all the form inputs
        static T Input<T>(T control) where T : Control
        {
            control.Font = new Font("Segoe UI", 12);
            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(0);
            return control;
        }

        static Button FilledButton(string text)
        {
            Button b = new Button();
            b.Text = text;
            b.Font = new Font("Segoe UI Semibold", 11);
            b.AutoSize = false;
            b.Size = new Size(180, 44);
            b.Margin = new Padding(0, 0, 10, 0);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = Green;
            b.ForeColor = Color.White;
            b.Cursor = Cursors.Hand;
            b.MouseEnter += (s, e) => b.BackColor = GreenHover;
            b.MouseLeave += (s, e) => b.BackColor = Green;
            return b;
        }

        static Button OutlineButton(string text, Color accent, Color hoverBack, int width)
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
            b.MouseEnter += (s, e) => b.BackColor = hoverBack;
            b.MouseLeave += (s, e) => b.BackColor = Color.White;
            return b;
        }

        // Keeps a date inside what the date picker allows
        static DateTime ClampDate(DateTimePicker picker, DateTime value)
        {
            if (value < picker.MinDate) return picker.MinDate;
            if (value > picker.MaxDate) return picker.MaxDate;
            return value;
        }

        // Runs one INSERT / UPDATE / DELETE. Values fill @p0, @p1, @p2... in order.
        static void Execute(string sql, params object[] values)
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                for (int i = 0; i < values.Length; i++)
                    cmd.Parameters.AddWithValue("@p" + i, values[i]);
                cmd.ExecuteNonQuery();
            }
        }

        // If the amount is more than what is owed, ask before saving it as an advance
        static bool ConfirmAdvance(decimal amount, MonthStatus st, DateTime month)
        {
            if (amount <= st.Balance) return true;

            DialogResult answer = MessageBox.Show(
                "This is ₱" + (amount - st.Balance).ToString("N2") + " more than the balance of ₱" +
                st.Balance.ToString("N2") + ".\n\n" +
                "The extra will be credited as an advance payment toward " +
                month.AddMonths(1).ToString("MMMM yyyy") + " and the following months.\n\n" +
                "Continue?",
                "Advance Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            return answer == DialogResult.Yes;
        }

        // Fills the tenant dropdown with active tenants.
        // includeTenantId = also include this tenant even if moved out (used when editing).
        static void LoadTenantChoices(ComboBox cbo, int includeTenantId)
        {
            cbo.Items.Clear();

            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand(
                        "SELECT t.tenant_id, t.full_name, t.monthly_rent, t.move_in_date, r.room_number " +
                        "FROM tenants t JOIN rooms r ON r.room_id = t.room_id " +
                        "WHERE t.is_active = 1 OR t.tenant_id = @include " +
                        "ORDER BY t.full_name", conn);
                    cmd.Parameters.AddWithValue("@include", includeTenantId);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TenantItem item = new TenantItem();
                            item.Id = Convert.ToInt32(reader["tenant_id"]);
                            item.Name = reader["full_name"].ToString();
                            item.Room = reader["room_number"].ToString();
                            item.Rent = Convert.ToDecimal(reader["monthly_rent"]);
                            item.MoveIn = Convert.ToDateTime(reader["move_in_date"]);
                            cbo.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        // Works out where a tenant stands for one month, counting advance payments
        // carried over from earlier months.
        // skipPaymentId = ignore that payment (used when editing it); 0 ignores nothing.
        static MonthStatus GetMonthStatus(TenantItem tenant, DateTime month, int skipPaymentId)
        {
            MonthStatus result = new MonthStatus();
            result.Balance = tenant.Rent;

            try
            {
                // Total paid for each month, up to the chosen month
                Dictionary<DateTime, decimal> paidByMonth = new Dictionary<DateTime, decimal>();

                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand(
                        "SELECT month_covered, SUM(amount) AS total FROM payments " +
                        "WHERE tenant_id = @tenant AND payment_id <> @skip AND month_covered <= @month " +
                        "GROUP BY month_covered", conn);
                    cmd.Parameters.AddWithValue("@tenant", tenant.Id);
                    cmd.Parameters.AddWithValue("@skip", skipPaymentId);
                    cmd.Parameters.AddWithValue("@month", month);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime m = Convert.ToDateTime(reader["month_covered"]);
                            m = new DateTime(m.Year, m.Month, 1);

                            decimal already;
                            paidByMonth.TryGetValue(m, out already);
                            paidByMonth[m] = already + Convert.ToDecimal(reader["total"]);
                        }
                    }
                }

                // Start from the move-in month (or the earliest payment, whichever is first)
                DateTime start = new DateTime(tenant.MoveIn.Year, tenant.MoveIn.Month, 1);
                foreach (DateTime m in paidByMonth.Keys)
                    if (m < start) start = m;
                if (start > month) start = month;

                // Walk month by month: any extra paid carries into the next month
                decimal credit = 0;
                for (DateTime m = start; m <= month; m = m.AddMonths(1))
                {
                    decimal paid;
                    paidByMonth.TryGetValue(m, out paid);

                    decimal available = credit + paid;

                    if (m == month)
                    {
                        result.Paid = paid;
                        result.CreditIn = credit;
                        result.Balance = Math.Max(0, tenant.Rent - available);
                        result.CreditOut = Math.Max(0, available - tenant.Rent);
                    }

                    credit = Math.Max(0, available - tenant.Rent);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }

            return result;
        }

        // Last 50 payments
        static void LoadRecent(ListView list, Label countLabel)
        {
            list.Items.Clear();

            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand(
                        "SELECT p.payment_id, p.tenant_id, p.payment_date, t.full_name, " +
                        "p.amount, p.month_covered, p.method " +
                        "FROM payments p JOIN tenants t ON t.tenant_id = p.tenant_id " +
                        "ORDER BY p.payment_id DESC LIMIT 50", conn);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            PaymentRow p = new PaymentRow();
                            p.Id = Convert.ToInt32(reader["payment_id"]);
                            p.TenantId = Convert.ToInt32(reader["tenant_id"]);
                            p.Amount = Convert.ToDecimal(reader["amount"]);
                            p.PaidDate = Convert.ToDateTime(reader["payment_date"]);
                            p.Month = Convert.ToDateTime(reader["month_covered"]);
                            p.Method = reader["method"].ToString();

                            ListViewItem item = new ListViewItem(p.PaidDate.ToString("MMM dd, yyyy"));
                            item.Tag = p;
                            item.SubItems.Add(reader["full_name"].ToString());
                            item.SubItems.Add("₱" + p.Amount.ToString("N2"));
                            item.SubItems.Add(p.Month.ToString("MMM yyyy"));
                            item.SubItems.Add(p.Method);
                            list.Items.Add(item);
                        }
                    }
                }

                countLabel.Text = list.Items.Count + (list.Items.Count == 1 ? " payment" : " payments");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
    }
}

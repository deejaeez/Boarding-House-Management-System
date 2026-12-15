
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BoardingHouseGUI
{
    static class RecordPaymentPage
    {
        public static void Show(Panel contentPanel)
        {
            contentPanel.Controls.Clear();
            contentPanel.BackColor = Color.FromArgb(243, 246, 244);

            PaymentRepository repository = new PaymentRepository();

            bool loading = false;
            PaymentMonthStatus status = null;

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 2;
            root.Padding = new Padding(40, 30, 40, 30);
            root.BackColor = Color.FromArgb(243, 246, 244);
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            FlowLayoutPanel header = new FlowLayoutPanel();
            header.Dock = DockStyle.Fill;
            header.FlowDirection = FlowDirection.TopDown;
            header.WrapContents = false;
            header.AutoSize = true;
            header.Margin = new Padding(0, 0, 0, 20);

            Label subtitle = new Label();
            subtitle.Text = "Record a tenant's rent payment and keep track of the latest transactions.";
            subtitle.Font = new Font("Segoe UI", 10.5f);
            subtitle.ForeColor = Color.FromArgb(115, 130, 122);
            subtitle.AutoSize = true;
            subtitle.Margin = new Padding(2, 2, 0, 0);

            header.Controls.Add(TitleLabel("Record Payment", 26));
            header.Controls.Add(subtitle);

            TableLayoutPanel body = new TableLayoutPanel();
            body.Dock = DockStyle.Fill;
            body.ColumnCount = 2;
            body.RowCount = 1;
            body.BackColor = Color.FromArgb(243, 246, 244);
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Form card
            Panel formCard = MakeCard();
            formCard.Margin = new Padding(0, 0, 14, 0);

            TableLayoutPanel form = new TableLayoutPanel();
            form.Dock = DockStyle.Top;
            form.AutoSize = true;
            form.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            form.ColumnCount = 1;
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            form.BackColor = Color.White;

            Label formTitle = TitleLabel("New Payment", 16);
            formTitle.Margin = new Padding(0, 0, 0, 4);

            ComboBox cboTenant = new ComboBox();
            cboTenant.Font = new Font("Segoe UI", 12);
            cboTenant.Dock = DockStyle.Fill;
            cboTenant.Margin = new Padding(0);
            cboTenant.DropDownStyle = ComboBoxStyle.DropDownList;
            LoadTenantChoices(cboTenant, repository);

            DateTimePicker dtpMonth = new DateTimePicker();
            dtpMonth.Font = new Font("Segoe UI", 12);
            dtpMonth.Dock = DockStyle.Fill;
            dtpMonth.Margin = new Padding(0);
            dtpMonth.Format = DateTimePickerFormat.Custom;
            dtpMonth.CustomFormat = "MMMM yyyy";
            dtpMonth.ShowUpDown = true;

            Label lblBalance = new Label();
            lblBalance.Dock = DockStyle.Fill;
            lblBalance.AutoSize = true;
            lblBalance.Font = new Font("Segoe UI Semibold", 10.5f);
            lblBalance.ForeColor = Color.FromArgb(52, 78, 65);
            lblBalance.BackColor = Color.FromArgb(233, 240, 236);
            lblBalance.Padding = new Padding(14, 10, 14, 10);
            lblBalance.Margin = new Padding(0, 14, 0, 0);
            lblBalance.Visible = false;

            NumericUpDown numAmount = new NumericUpDown();
            numAmount.Font = new Font("Segoe UI", 12);
            numAmount.Dock = DockStyle.Fill;
            numAmount.Margin = new Padding(0);
            numAmount.Maximum = 1000000;
            numAmount.DecimalPlaces = 2;
            numAmount.Increment = 100;
            numAmount.ThousandsSeparator = true;

            ComboBox cboMethod = new ComboBox();
            cboMethod.Font = new Font("Segoe UI", 12);
            cboMethod.Dock = DockStyle.Fill;
            cboMethod.Margin = new Padding(0);
            cboMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMethod.Items.AddRange(new object[] { "Cash", "GCash", "Bank Transfer" });
            cboMethod.SelectedIndex = 0;

            DateTimePicker dtpPaid = new DateTimePicker();
            dtpPaid.Font = new Font("Segoe UI", 12);
            dtpPaid.Dock = DockStyle.Fill;
            dtpPaid.Margin = new Padding(0);
            dtpPaid.Format = DateTimePickerFormat.Short;

            Button btnSave = FilledButton("Save Payment");

            FlowLayoutPanel formButtons = new FlowLayoutPanel();
            formButtons.Dock = DockStyle.Fill;
            formButtons.AutoSize = false;
            formButtons.WrapContents = false;
            formButtons.FlowDirection = FlowDirection.RightToLeft;
            formButtons.Margin = new Padding(0);
            formButtons.BackColor = Color.White;
            formButtons.Controls.Add(btnSave);

            form.Controls.AddRange(new Control[] {
                formTitle, FieldLabel("Tenant"), cboTenant
            });

            if (cboTenant.Items.Count == 0)
            {
                Label noTenants = new Label();
                noTenants.Text = "No active tenants yet. Add a tenant first.";
                noTenants.Font = new Font("Segoe UI", 9.5f);
                noTenants.ForeColor = Color.FromArgb(185, 60, 60);
                noTenants.AutoSize = true;
                noTenants.Margin = new Padding(0, 6, 0, 0);
                form.Controls.Add(noTenants);
            }

            form.Controls.AddRange(new Control[] {
                FieldLabel("Payment for Month"), dtpMonth, lblBalance,
                FieldLabel("Amount (₱)"), numAmount,
                FieldLabel("Payment Method"), cboMethod,
                FieldLabel("Date Paid"), dtpPaid
            });

            Panel formContent = new Panel();
            formContent.Dock = DockStyle.Fill;
            formContent.AutoScroll = true;
            formContent.Controls.Add(form);

            TableLayoutPanel formCardLayout = new TableLayoutPanel();
            formCardLayout.Dock = DockStyle.Fill;
            formCardLayout.ColumnCount = 1;
            formCardLayout.RowCount = 2;
            formCardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            formCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            formCardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            formCardLayout.BackColor = Color.White;
            formCardLayout.Controls.Add(formContent, 0, 0);
            formCardLayout.Controls.Add(formButtons, 0, 1);
            formCard.Controls.Add(formCardLayout);

            // Recent payments card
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

            Label listTitle = TitleLabel("Recent Payments", 16);
            listTitle.Margin = new Padding(0, 0, 0, 12);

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

            lstRecent.Columns.Add("Date", 130);
            lstRecent.Columns.Add("Tenant", 280);
            lstRecent.Columns.Add("Amount", 130);
            lstRecent.Columns.Add("For Month", 150);
            lstRecent.Columns.Add("Method", 150);

            Button btnDelete = OutlineButton("Delete", Color.FromArgb(185, 60, 60), 160);

            FlowLayoutPanel listButtons = new FlowLayoutPanel();
            listButtons.Dock = DockStyle.Fill;
            listButtons.AutoSize = false;
            listButtons.WrapContents = false;
            listButtons.FlowDirection = FlowDirection.RightToLeft;
            listButtons.Margin = new Padding(0);
            listButtons.BackColor = Color.White;
            listButtons.Controls.Add(btnDelete);

            listLayout.Controls.Add(listTitle, 0, 0);
            listLayout.Controls.Add(lstRecent, 0, 1);
            listLayout.Controls.Add(listButtons, 0, 2);
            listCard.Controls.Add(listLayout);

            LoadRecent(lstRecent, repository);

            // Balance display
            void ShowBalanceBox()
            {
                PaymentTenant tenant = cboTenant.SelectedItem as PaymentTenant;

                if (tenant == null || status == null)
                {
                    lblBalance.Text = "";
                    lblBalance.Visible = false;
                    return;
                }

                DateTime month = new DateTime(dtpMonth.Value.Year, dtpMonth.Value.Month, 1);

                string text = "Rent:  ₱" + tenant.Rent.ToString("N2") + "\n" +
                              "Paid this month:  ₱" + status.Paid.ToString("N2") + "\n";

                if (status.CreditIn > 0)
                    text += "Advance from earlier months:  ₱" + status.CreditIn.ToString("N2") + "\n";

                text += "Balance:  ₱" + status.Balance.ToString("N2");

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

            void UpdateBalance(bool setAmount)
            {
                PaymentTenant tenant = cboTenant.SelectedItem as PaymentTenant;

                if (tenant == null)
                {
                    status = null;
                    ShowBalanceBox();
                    return;
                }

                DateTime month = new DateTime(dtpMonth.Value.Year, dtpMonth.Value.Month, 1);
                status = repository.GetMonthStatus(tenant, month);

                if (setAmount)
                {
                    bool before = loading;
                    loading = true;
                    numAmount.Value = Math.Min(numAmount.Maximum, status.Balance);
                    loading = before;
                }

                ShowBalanceBox();
            }

            cboTenant.SelectedIndexChanged += (s, e) =>
            {
                if (!loading) UpdateBalance(true);
            };

            dtpMonth.ValueChanged += (s, e) =>
            {
                if (!loading) UpdateBalance(true);
            };

            numAmount.ValueChanged += (s, e) =>
            {
                if (!loading) ShowBalanceBox();
            };

            bool InputIsOk(PaymentTenant tenant, DateTime month)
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

                return ConfirmAdvance(
                    numAmount.Value,
                    repository.GetMonthStatus(tenant, month),
                    month);
            }

            // Delete payment
            btnDelete.Click += (s, e) =>
            {
                if (lstRecent.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Please select a payment from the list first.");
                    return;
                }

                ListViewItem row = lstRecent.SelectedItems[0];
                int paymentId = Convert.ToInt32(row.Tag);

                DialogResult answer = MessageBox.Show(
                    "Delete the " + row.SubItems[2].Text + " payment from " + row.SubItems[1].Text +
                    " (" + row.SubItems[3].Text + ")? This cannot be undone.",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (answer != DialogResult.Yes) return;

                try
                {
                    repository.Delete(paymentId);
                    LoadRecent(lstRecent, repository);
                    UpdateBalance(false);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            };

            // Save payment
            btnSave.Click += (s, e) =>
            {
                PaymentTenant tenant = cboTenant.SelectedItem as PaymentTenant;
                DateTime month = new DateTime(dtpMonth.Value.Year, dtpMonth.Value.Month, 1);

                if (!InputIsOk(tenant, month)) return;

                try
                {
                    Payment payment = new Payment();
                    payment.TenantId = tenant.Id;
                    payment.Amount = numAmount.Value;
                    payment.PaymentDate = dtpPaid.Value.Date;
                    payment.MonthCovered = month;
                    payment.Method = cboMethod.Text;

                    repository.Add(payment);

                    PaymentMonthStatus after = repository.GetMonthStatus(tenant, month);
                    string message = "Payment recorded for " + tenant.Name + ".";

                    if (after.CreditOut > 0)
                        message += "\n\n₱" + after.CreditOut.ToString("N2") +
                                   " advance will be applied to " +
                                   month.AddMonths(1).ToString("MMMM yyyy") + ".";

                    MessageBox.Show(message);
                    Show(contentPanel);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            };

            body.Controls.Add(formCard, 0, 0);
            body.Controls.Add(listCard, 1, 0);

            root.Controls.Add(header, 0, 0);
            root.Controls.Add(body, 0, 1);

            contentPanel.Controls.Add(root);
        }

        // Helpers
        static Panel MakeCard()
        {
            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.BackColor = Color.White;
            card.Padding = new Padding(28);
            card.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Color.FromArgb(222, 229, 225)))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
            return card;
        }

        static Label TitleLabel(string text, float size)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Georgia", size, FontStyle.Italic);
            lbl.ForeColor = Color.FromArgb(52, 78, 65);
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
            lbl.ForeColor = Color.FromArgb(52, 78, 65);
            lbl.Margin = new Padding(0, 14, 0, 6);
            return lbl;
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
            b.BackColor = Color.FromArgb(52, 78, 65);
            b.ForeColor = Color.White;
            b.Cursor = Cursors.Hand;
            return b;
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

        static bool ConfirmAdvance(decimal amount, PaymentMonthStatus st, DateTime month)
        {
            if (amount <= st.Balance) return true;

            DialogResult answer = MessageBox.Show(
                "This is ₱" + (amount - st.Balance).ToString("N2") +
                " more than the balance of ₱" + st.Balance.ToString("N2") + ".\n\n" +
                "The extra will be credited as an advance payment toward " +
                month.AddMonths(1).ToString("MMMM yyyy") + " and the following months.\n\n" +
                "Continue?",
                "Advance Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            return answer == DialogResult.Yes;
        }

        static void LoadTenantChoices(ComboBox cbo, PaymentRepository repository)
        {
            cbo.Items.Clear();

            try
            {
                foreach (PaymentTenant tenant in repository.GetActiveTenants())
                    cbo.Items.Add(tenant);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        static void LoadRecent(ListView list, PaymentRepository repository)
        {
            list.Items.Clear();

            try
            {
                foreach (Payment payment in repository.GetRecent())
                {
                    ListViewItem item = new ListViewItem(
                        payment.PaymentDate.ToString("MMM dd, yyyy"));

                    item.Tag = payment.Id;
                    item.SubItems.Add(payment.TenantName);
                    item.SubItems.Add("₱" + payment.Amount.ToString("N2"));
                    item.SubItems.Add(payment.MonthCovered.ToString("MMM yyyy"));
                    item.SubItems.Add(payment.Method);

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

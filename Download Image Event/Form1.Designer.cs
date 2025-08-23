using System.Drawing.Drawing2D;
using System.Reflection;

namespace Download_Image_Event
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            TransactionGridView = new Guna.UI2.WinForms.Guna2DataGridView();
            Id = new DataGridViewTextBoxColumn();
            fromDatePicker = new Guna.UI2.WinForms.Guna2DateTimePicker();
            toDatePicker = new Guna.UI2.WinForms.Guna2DateTimePicker();
            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            searchButton = new Guna.UI2.WinForms.Guna2GradientButton();
            guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            downloadButton = new Guna.UI2.WinForms.Guna2Button();
            saveFileDialog1 = new SaveFileDialog();
            guna2TextBox1 = new Guna.UI2.WinForms.Guna2TextBox();
            guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            ProgressBarDownload = new Guna.UI2.WinForms.Guna2ProgressBar();
            boothComboBox = new ReaLTaiizor.Controls.AloneComboBox();
            ((System.ComponentModel.ISupportInitialize)TransactionGridView).BeginInit();
            SuspendLayout();
            // 
            // TransactionGridView
            // 
            dataGridViewCellStyle1.BackColor = Color.White;
            TransactionGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            TransactionGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            TransactionGridView.ColumnHeadersHeight = 4;
            TransactionGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            TransactionGridView.Columns.AddRange(new DataGridViewColumn[] { Id });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            TransactionGridView.DefaultCellStyle = dataGridViewCellStyle3;
            TransactionGridView.GridColor = Color.FromArgb(231, 229, 255);
            TransactionGridView.Location = new Point(12, 185);
            TransactionGridView.Name = "TransactionGridView";
            TransactionGridView.RowHeadersVisible = false;
            TransactionGridView.Size = new Size(913, 295);
            TransactionGridView.TabIndex = 0;
            TransactionGridView.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            TransactionGridView.ThemeStyle.AlternatingRowsStyle.Font = null;
            TransactionGridView.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            TransactionGridView.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            TransactionGridView.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            TransactionGridView.ThemeStyle.BackColor = Color.White;
            TransactionGridView.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            TransactionGridView.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            TransactionGridView.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            TransactionGridView.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            TransactionGridView.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            TransactionGridView.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            TransactionGridView.ThemeStyle.HeaderStyle.Height = 4;
            TransactionGridView.ThemeStyle.ReadOnly = false;
            TransactionGridView.ThemeStyle.RowsStyle.BackColor = Color.White;
            TransactionGridView.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            TransactionGridView.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            TransactionGridView.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            TransactionGridView.ThemeStyle.RowsStyle.Height = 25;
            TransactionGridView.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            TransactionGridView.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            TransactionGridView.CellFormatting += TransactionGridView_CellFormatting_1;
            // 
            // Id
            // 
            Id.HeaderText = "Column1";
            Id.Name = "Id";
            Id.ReadOnly = true;
            Id.Visible = false;
            // 
            // fromDatePicker
            // 
            fromDatePicker.Checked = true;
            fromDatePicker.CustomizableEdges = customizableEdges1;
            fromDatePicker.Font = new Font("Segoe UI", 9F);
            fromDatePicker.Format = DateTimePickerFormat.Long;
            fromDatePicker.Location = new Point(76, 127);
            fromDatePicker.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            fromDatePicker.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            fromDatePicker.Name = "fromDatePicker";
            fromDatePicker.ShadowDecoration.CustomizableEdges = customizableEdges2;
            fromDatePicker.Size = new Size(172, 36);
            fromDatePicker.TabIndex = 2;
            fromDatePicker.Value = new DateTime(2025, 8, 22, 21, 37, 3, 508);
            // 
            // toDatePicker
            // 
            toDatePicker.Checked = true;
            toDatePicker.CustomizableEdges = customizableEdges3;
            toDatePicker.Font = new Font("Segoe UI", 9F);
            toDatePicker.Format = DateTimePickerFormat.Long;
            toDatePicker.Location = new Point(329, 127);
            toDatePicker.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            toDatePicker.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            toDatePicker.Name = "toDatePicker";
            toDatePicker.ShadowDecoration.CustomizableEdges = customizableEdges4;
            toDatePicker.Size = new Size(171, 36);
            toDatePicker.TabIndex = 3;
            toDatePicker.Value = new DateTime(2025, 8, 22, 21, 37, 12, 750);
            // 
            // guna2HtmlLabel1
            // 
            guna2HtmlLabel1.BackColor = Color.Transparent;
            guna2HtmlLabel1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2HtmlLabel1.Location = new Point(12, 130);
            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            guna2HtmlLabel1.Size = new Size(58, 23);
            guna2HtmlLabel1.TabIndex = 4;
            guna2HtmlLabel1.Text = "Từ ngày";
            guna2HtmlLabel1.Click += guna2HtmlLabel1_Click;
            // 
            // guna2HtmlLabel2
            // 
            guna2HtmlLabel2.BackColor = Color.Transparent;
            guna2HtmlLabel2.Font = new Font("Segoe UI", 12F);
            guna2HtmlLabel2.Location = new Point(527, 127);
            guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            guna2HtmlLabel2.Size = new Size(44, 23);
            guna2HtmlLabel2.TabIndex = 5;
            guna2HtmlLabel2.Text = "Booth";
            // 
            // guna2HtmlLabel3
            // 
            guna2HtmlLabel3.BackColor = Color.Transparent;
            guna2HtmlLabel3.Font = new Font("Segoe UI", 12F);
            guna2HtmlLabel3.Location = new Point(254, 130);
            guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            guna2HtmlLabel3.Size = new Size(69, 23);
            guna2HtmlLabel3.TabIndex = 6;
            guna2HtmlLabel3.Text = "Đến ngày";
            // 
            // searchButton
            // 
            searchButton.CustomizableEdges = customizableEdges5;
            searchButton.DisabledState.BorderColor = Color.DarkGray;
            searchButton.DisabledState.CustomBorderColor = Color.DarkGray;
            searchButton.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            searchButton.DisabledState.FillColor2 = Color.FromArgb(169, 169, 169);
            searchButton.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            searchButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            searchButton.ForeColor = Color.White;
            searchButton.Location = new Point(794, 127);
            searchButton.Name = "searchButton";
            searchButton.ShadowDecoration.CustomizableEdges = customizableEdges6;
            searchButton.Size = new Size(131, 37);
            searchButton.TabIndex = 8;
            searchButton.Text = "Tìm kiếm";
            searchButton.Click += searchButton_Click;
            // 
            // guna2Button1
            // 
            guna2Button1.CustomizableEdges = customizableEdges7;
            guna2Button1.DisabledState.BorderColor = Color.DarkGray;
            guna2Button1.DisabledState.CustomBorderColor = Color.DarkGray;
            guna2Button1.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            guna2Button1.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            guna2Button1.Font = new Font("Segoe UI", 9F);
            guna2Button1.ForeColor = Color.White;
            guna2Button1.Location = new Point(12, 499);
            guna2Button1.Name = "guna2Button1";
            guna2Button1.ShadowDecoration.CustomizableEdges = customizableEdges8;
            guna2Button1.Size = new Size(140, 33);
            guna2Button1.TabIndex = 10;
            guna2Button1.Text = "Chọn tất cả";
            guna2Button1.Click += guna2Button1_Click;
            // 
            // downloadButton
            // 
            downloadButton.CustomizableEdges = customizableEdges9;
            downloadButton.DisabledState.BorderColor = Color.DarkGray;
            downloadButton.DisabledState.CustomBorderColor = Color.DarkGray;
            downloadButton.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            downloadButton.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            downloadButton.Font = new Font("Segoe UI", 9F);
            downloadButton.ForeColor = Color.White;
            downloadButton.Location = new Point(745, 499);
            downloadButton.Name = "downloadButton";
            downloadButton.ShadowDecoration.CustomizableEdges = customizableEdges10;
            downloadButton.Size = new Size(180, 33);
            downloadButton.TabIndex = 11;
            downloadButton.Text = "Tải xuống";
            downloadButton.Click += downloadButton_Click;
            // 
            // guna2TextBox1
            // 
            guna2TextBox1.CustomizableEdges = customizableEdges11;
            guna2TextBox1.DefaultText = "D:\\Download";
            guna2TextBox1.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            guna2TextBox1.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            guna2TextBox1.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            guna2TextBox1.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            guna2TextBox1.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2TextBox1.Font = new Font("Segoe UI", 9F);
            guna2TextBox1.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2TextBox1.Location = new Point(263, 499);
            guna2TextBox1.Name = "guna2TextBox1";
            guna2TextBox1.PlaceholderText = "";
            guna2TextBox1.SelectedText = "";
            guna2TextBox1.ShadowDecoration.CustomizableEdges = customizableEdges12;
            guna2TextBox1.Size = new Size(330, 33);
            guna2TextBox1.TabIndex = 12;
            // 
            // guna2Button2
            // 
            guna2Button2.CustomizableEdges = customizableEdges13;
            guna2Button2.DisabledState.BorderColor = Color.DarkGray;
            guna2Button2.DisabledState.CustomBorderColor = Color.DarkGray;
            guna2Button2.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            guna2Button2.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            guna2Button2.Font = new Font("Segoe UI", 9F);
            guna2Button2.ForeColor = Color.White;
            guna2Button2.Location = new Point(599, 499);
            guna2Button2.Name = "guna2Button2";
            guna2Button2.ShadowDecoration.CustomizableEdges = customizableEdges14;
            guna2Button2.Size = new Size(120, 33);
            guna2Button2.TabIndex = 13;
            guna2Button2.Text = "Chọn đường dẫn";
            guna2Button2.Click += guna2Button2_Click;
            // 
            // ProgressBarDownload
            // 
            ProgressBarDownload.CustomizableEdges = customizableEdges15;
            ProgressBarDownload.Location = new Point(12, 499);
            ProgressBarDownload.Name = "ProgressBarDownload";
            ProgressBarDownload.ShadowDecoration.CustomizableEdges = customizableEdges16;
            ProgressBarDownload.Size = new Size(913, 33);
            ProgressBarDownload.TabIndex = 14;
            ProgressBarDownload.Text = "guna2ProgressBar1";
            ProgressBarDownload.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            // 
            // boothComboBox
            // 
            boothComboBox.DrawMode = DrawMode.OwnerDrawFixed;
            boothComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            boothComboBox.EnabledCalc = true;
            boothComboBox.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            boothComboBox.ForeColor = SystemColors.Control;
            boothComboBox.FormattingEnabled = true;
            boothComboBox.ItemHeight = 20;
            boothComboBox.Location = new Point(577, 127);
            boothComboBox.Name = "boothComboBox";
            boothComboBox.Size = new Size(211, 26);
            boothComboBox.TabIndex = 15;
            boothComboBox.SelectedIndexChanged += aloneComboBox1_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(964, 562);
            Controls.Add(boothComboBox);
            Controls.Add(ProgressBarDownload);
            Controls.Add(guna2Button2);
            Controls.Add(guna2TextBox1);
            Controls.Add(downloadButton);
            Controls.Add(guna2Button1);
            Controls.Add(searchButton);
            Controls.Add(guna2HtmlLabel3);
            Controls.Add(guna2HtmlLabel2);
            Controls.Add(guna2HtmlLabel1);
            Controls.Add(toDatePicker);
            Controls.Add(fromDatePicker);
            Controls.Add(TransactionGridView);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)TransactionGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2DataGridView TransactionGridView;
        private Guna.UI2.WinForms.Guna2DateTimePicker fromDatePicker;
        private Guna.UI2.WinForms.Guna2DateTimePicker toDatePicker;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2GradientButton searchButton;
        private DataGridViewTextBoxColumn Id;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2Button downloadButton;
        private SaveFileDialog saveFileDialog1;
        private Guna.UI2.WinForms.Guna2TextBox guna2TextBox1;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;
        private Guna.UI2.WinForms.Guna2ProgressBar ProgressBarDownload;

        private void ApplySoftTheme()
        {
            // ===== Palette dịu mắt (giữ nguyên control types) =====
            Color primary = Color.FromArgb(88, 101, 242);     // xanh tím dịu
            Color primary2 = Color.FromArgb(98, 114, 254);    // gradient end
            Color accent = Color.FromArgb(56, 189, 248);      // xanh nhẹ cho hover
            Color danger = Color.FromArgb(244, 63, 94);       // đỏ hồng nhạt (nếu cần)
            Color bg = Color.White;
            Color text = Color.FromArgb(30, 41, 59);          // slate-800
            Color subText = Color.FromArgb(71, 85, 105);      // slate-600
            Color gridLine = Color.FromArgb(231, 229, 255);   // tím rất nhạt

            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10f, FontStyle.Regular);

            // ===== DatePickers =====
            fromDatePicker.BorderRadius = 10;
            fromDatePicker.FillColor = Color.White;
            fromDatePicker.ForeColor = text;
            fromDatePicker.Format = DateTimePickerFormat.Custom;
            fromDatePicker.CustomFormat = "dd/MM/yyyy";
            fromDatePicker.HoverState.FillColor = Color.FromArgb(248, 250, 252);

            toDatePicker.BorderRadius = 10;
            toDatePicker.FillColor = Color.White;
            toDatePicker.ForeColor = text;
            toDatePicker.Format = DateTimePickerFormat.Custom;
            toDatePicker.CustomFormat = "dd/MM/yyyy";
            toDatePicker.HoverState.FillColor = Color.FromArgb(248, 250, 252);

            // ===== Labels =====
            guna2HtmlLabel1.ForeColor = subText;
            guna2HtmlLabel2.ForeColor = subText;
            guna2HtmlLabel3.ForeColor = subText;
            guna2HtmlLabel1.BackColor = Color.Transparent;
            guna2HtmlLabel2.BackColor = Color.Transparent;
            guna2HtmlLabel3.BackColor = Color.Transparent;

            // ===== ComboBox (giữ System.Windows.Forms.ComboBox) =====
            boothComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            boothComboBox.FlatStyle = FlatStyle.Standard;
            boothComboBox.BackColor = Color.White;
            boothComboBox.ForeColor = text;

            // ===== Buttons =====
            // Search (Gradient)
            searchButton.BorderRadius = 12;
            searchButton.FillColor = primary;
            searchButton.FillColor2 = primary2;
            searchButton.GradientMode = LinearGradientMode.ForwardDiagonal;
            searchButton.HoverState.FillColor = Color.FromArgb(79, 93, 230);
            searchButton.HoverState.FillColor2 = Color.FromArgb(109, 125, 255);
            searchButton.ShadowDecoration.Enabled = true;
            searchButton.ShadowDecoration.Depth = 4;

            // Chọn tất cả
            guna2Button1.BorderRadius = 10;
            guna2Button1.FillColor = Color.FromArgb(241, 245, 249);
            guna2Button1.ForeColor = text;
            guna2Button1.HoverState.FillColor = Color.FromArgb(226, 232, 240);

            // Download
            downloadButton.BorderRadius = 10;
            downloadButton.FillColor = primary;
            downloadButton.HoverState.FillColor = Color.FromArgb(79, 93, 230);

            // Browse path
            guna2Button2.BorderRadius = 10;
            guna2Button2.FillColor = Color.FromArgb(241, 245, 249);
            guna2Button2.ForeColor = text;
            guna2Button2.HoverState.FillColor = Color.FromArgb(226, 232, 240);

            // ===== TextBox path =====
            guna2TextBox1.BorderRadius = 10;
            guna2TextBox1.PlaceholderText = "Chọn thư mục tải xuống…";
            guna2TextBox1.PlaceholderForeColor = Color.FromArgb(148, 163, 184);
            guna2TextBox1.FillColor = Color.White;

            // ===== ProgressBar =====
            ProgressBarDownload.BorderRadius = 10;
            ProgressBarDownload.FillColor = Color.FromArgb(241, 245, 249);
            ProgressBarDownload.ProgressColor = primary;
            ProgressBarDownload.ProgressColor2 = primary2;
            ProgressBarDownload.Visible = false; // chỉ hiện khi tải

            // ===== DataGridView mềm + mượt =====
            // Double-buffer để kéo/scroll mượt
            EnableDoubleBuffer(TransactionGridView);

            TransactionGridView.EnableHeadersVisualStyles = false;
            TransactionGridView.BackgroundColor = Color.White;
            TransactionGridView.GridColor = gridLine;

            TransactionGridView.ColumnHeadersDefaultCellStyle.BackColor = primary;
            TransactionGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            TransactionGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold);
            TransactionGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            TransactionGridView.ColumnHeadersHeight = 40; // từ 4 -> 40 (đọc dễ)
            TransactionGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            TransactionGridView.DefaultCellStyle.BackColor = Color.White;
            TransactionGridView.DefaultCellStyle.ForeColor = text;
            TransactionGridView.DefaultCellStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            TransactionGridView.DefaultCellStyle.SelectionForeColor = text;
            TransactionGridView.DefaultCellStyle.Font = new Font("Segoe UI", 10f);

            TransactionGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 252);

            TransactionGridView.RowTemplate.Height = 36;
            TransactionGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            TransactionGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            TransactionGridView.MultiSelect = true;

            // Ẩn cột Id (đã có), đảm bảo header hiển thị đẹp
            Id.HeaderText = "Id";
            Id.Visible = false;

            // ===== Anchor để co giãn hợp lý =====
            TransactionGridView.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            fromDatePicker.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            toDatePicker.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            boothComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            searchButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            guna2Button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            guna2TextBox1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            guna2Button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            downloadButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            ProgressBarDownload.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // ===== Khoảng cách nhỏ để nhìn thoáng =====
            // (Giữ layout gốc của bạn, chỉ tinh chỉnh nhẹ)
            TransactionGridView.Location = new Point(12, 185);
            TransactionGridView.Size = new Size(this.ClientSize.Width - 51, this.ClientSize.Height - 260);
        }

        private static void EnableDoubleBuffer(DataGridView dgv)
        {
            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null, dgv, new object[] { true }
            );
            dgv.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(dgv, true, null);
        }

        // Gợi ý: khi bắt đầu tải, bật progress và đổi con trỏ:
        private void StartProgress()
        {
            ProgressBarDownload.Value = 0;
            ProgressBarDownload.Visible = true;
            this.UseWaitCursor = true;
            this.Cursor = Cursors.WaitCursor;
        }

        private void StopProgress()
        {
            ProgressBarDownload.Visible = false;
            this.UseWaitCursor = false;
            this.Cursor = Cursors.Default;
        }
        private ReaLTaiizor.Controls.AloneComboBox boothComboBox;
    }
}

namespace Code_Generator
{
    partial class frmMainScreen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cbDatabaseEngines = new ComboBox();
            txtUserID = new TextBox();
            txtPassword = new TextBox();
            cbDatabases = new ComboBox();
            txtServer = new TextBox();
            btnConnect = new Button();
            lblSelecteDatabaseEngineTitle = new Label();
            lblServerTitle = new Label();
            lblDatabasesTitle = new Label();
            lblUserIDTitle = new Label();
            lblPasswordTitle = new Label();
            btnGenerate = new Button();
            sfdDataAccessLayer = new SaveFileDialog();
            prGenerationProgress = new Krypton.Toolkit.KryptonProgressBar();
            chkRememberSettings = new CheckBox();
            sfdBusinessLayer = new SaveFileDialog();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            lblGenerationTimeTitle = new Label();
            lblGenerationTime = new Label();
            SuspendLayout();
            // 
            // cbDatabaseEngines
            // 
            cbDatabaseEngines.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cbDatabaseEngines.AutoCompleteSource = AutoCompleteSource.ListItems;
            cbDatabaseEngines.BackColor = Color.FromArgb(246, 246, 246);
            cbDatabaseEngines.ForeColor = Color.FromArgb(10, 10, 10);
            cbDatabaseEngines.FormattingEnabled = true;
            cbDatabaseEngines.Location = new Point(378, 45);
            cbDatabaseEngines.Name = "cbDatabaseEngines";
            cbDatabaseEngines.Size = new Size(175, 38);
            cbDatabaseEngines.TabIndex = 0;
            cbDatabaseEngines.SelectedIndexChanged += cbDatabaseEngines_SelectedIndexChanged;
            // 
            // txtUserID
            // 
            txtUserID.BackColor = Color.FromArgb(246, 246, 246);
            txtUserID.Location = new Point(435, 183);
            txtUserID.Name = "txtUserID";
            txtUserID.Size = new Size(337, 38);
            txtUserID.TabIndex = 2;
            txtUserID.Visible = false;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(246, 246, 246);
            txtPassword.Location = new Point(814, 183);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(337, 38);
            txtPassword.TabIndex = 3;
            txtPassword.Visible = false;
            // 
            // cbDatabases
            // 
            cbDatabases.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cbDatabases.AutoCompleteSource = AutoCompleteSource.ListItems;
            cbDatabases.BackColor = Color.FromArgb(246, 246, 246);
            cbDatabases.FormattingEnabled = true;
            cbDatabases.Location = new Point(57, 366);
            cbDatabases.MaxDropDownItems = 100;
            cbDatabases.Name = "cbDatabases";
            cbDatabases.Size = new Size(251, 38);
            cbDatabases.TabIndex = 5;
            cbDatabases.Visible = false;
            // 
            // txtServer
            // 
            txtServer.BackColor = Color.FromArgb(246, 246, 246);
            txtServer.Location = new Point(57, 183);
            txtServer.Name = "txtServer";
            txtServer.Size = new Size(337, 38);
            txtServer.TabIndex = 1;
            txtServer.Visible = false;
            // 
            // btnConnect
            // 
            btnConnect.BackColor = Color.Purple;
            btnConnect.Font = new Font("Tahoma", 19F, FontStyle.Bold);
            btnConnect.Location = new Point(1199, 173);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(226, 58);
            btnConnect.TabIndex = 4;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = false;
            btnConnect.Visible = false;
            btnConnect.Click += btnConnect_Click;
            // 
            // lblSelecteDatabaseEngineTitle
            // 
            lblSelecteDatabaseEngineTitle.AutoSize = true;
            lblSelecteDatabaseEngineTitle.Location = new Point(57, 49);
            lblSelecteDatabaseEngineTitle.Name = "lblSelecteDatabaseEngineTitle";
            lblSelecteDatabaseEngineTitle.Size = new Size(304, 31);
            lblSelecteDatabaseEngineTitle.TabIndex = 6;
            lblSelecteDatabaseEngineTitle.Text = "Select Database Engine :";
            // 
            // lblServerTitle
            // 
            lblServerTitle.AutoSize = true;
            lblServerTitle.Location = new Point(57, 139);
            lblServerTitle.Name = "lblServerTitle";
            lblServerTitle.Size = new Size(104, 31);
            lblServerTitle.TabIndex = 7;
            lblServerTitle.Text = "Server :";
            lblServerTitle.Visible = false;
            // 
            // lblDatabasesTitle
            // 
            lblDatabasesTitle.AutoSize = true;
            lblDatabasesTitle.Location = new Point(57, 322);
            lblDatabasesTitle.Name = "lblDatabasesTitle";
            lblDatabasesTitle.Size = new Size(152, 31);
            lblDatabasesTitle.TabIndex = 8;
            lblDatabasesTitle.Text = "Databases :";
            lblDatabasesTitle.Visible = false;
            // 
            // lblUserIDTitle
            // 
            lblUserIDTitle.AutoSize = true;
            lblUserIDTitle.Location = new Point(435, 139);
            lblUserIDTitle.Name = "lblUserIDTitle";
            lblUserIDTitle.Size = new Size(119, 31);
            lblUserIDTitle.TabIndex = 9;
            lblUserIDTitle.Text = "User ID :";
            lblUserIDTitle.Visible = false;
            // 
            // lblPasswordTitle
            // 
            lblPasswordTitle.AutoSize = true;
            lblPasswordTitle.Location = new Point(814, 139);
            lblPasswordTitle.Name = "lblPasswordTitle";
            lblPasswordTitle.Size = new Size(139, 31);
            lblPasswordTitle.TabIndex = 10;
            lblPasswordTitle.Text = "Password :";
            lblPasswordTitle.Visible = false;
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.Purple;
            btnGenerate.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 0);
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Font = new Font("Tahoma", 19F, FontStyle.Bold);
            btnGenerate.Location = new Point(446, 585);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(611, 80);
            btnGenerate.TabIndex = 6;
            btnGenerate.Text = "Generate Business And DataAccess Layers";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Visible = false;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // prGenerationProgress
            // 
            prGenerationProgress.Location = new Point(518, 605);
            prGenerationProgress.MarqueeAnimationSpeed = 16;
            prGenerationProgress.Name = "prGenerationProgress";
            prGenerationProgress.Size = new Size(418, 45);
            prGenerationProgress.StateCommon.Back.Color1 = Color.Green;
            prGenerationProgress.StateCommon.Back.Color2 = Color.Green;
            prGenerationProgress.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            prGenerationProgress.StateCommon.Back.GraphicsHint = Krypton.Toolkit.PaletteGraphicsHint.None;
            prGenerationProgress.StateCommon.Border.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            prGenerationProgress.StateDisabled.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            prGenerationProgress.StateNormal.Back.Color1 = Color.Indigo;
            prGenerationProgress.StateNormal.Back.Color2 = Color.Purple;
            prGenerationProgress.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Rounded;
            prGenerationProgress.Style = ProgressBarStyle.Marquee;
            prGenerationProgress.TabIndex = 12;
            prGenerationProgress.TextBackdropColor = Color.Empty;
            prGenerationProgress.TextShadowColor = Color.Empty;
            prGenerationProgress.ValueBackColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            prGenerationProgress.Values.Text = "";
            prGenerationProgress.Visible = false;
            // 
            // chkRememberSettings
            // 
            chkRememberSettings.AutoSize = true;
            chkRememberSettings.Checked = true;
            chkRememberSettings.CheckState = CheckState.Checked;
            chkRememberSettings.Location = new Point(57, 247);
            chkRememberSettings.Name = "chkRememberSettings";
            chkRememberSettings.Size = new Size(259, 35);
            chkRememberSettings.TabIndex = 13;
            chkRememberSettings.Text = "Remember Settings";
            chkRememberSettings.UseVisualStyleBackColor = true;
            chkRememberSettings.Visible = false;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // lblGenerationTimeTitle
            // 
            lblGenerationTimeTitle.AutoSize = true;
            lblGenerationTimeTitle.Location = new Point(446, 366);
            lblGenerationTimeTitle.Name = "lblGenerationTimeTitle";
            lblGenerationTimeTitle.Size = new Size(275, 31);
            lblGenerationTimeTitle.TabIndex = 14;
            lblGenerationTimeTitle.Text = "Total Genration Time :";
            lblGenerationTimeTitle.Visible = false;
            // 
            // lblGenerationTime
            // 
            lblGenerationTime.AutoSize = true;
            lblGenerationTime.ForeColor = Color.FromArgb(192, 255, 255);
            lblGenerationTime.Location = new Point(726, 366);
            lblGenerationTime.Name = "lblGenerationTime";
            lblGenerationTime.Size = new Size(62, 31);
            lblGenerationTime.TabIndex = 15;
            lblGenerationTime.Text = "????";
            lblGenerationTime.Visible = false;
            // 
            // frmMainScreen
            // 
            AutoScaleDimensions = new SizeF(14F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 30);
            ClientSize = new Size(1473, 789);
            Controls.Add(lblGenerationTime);
            Controls.Add(lblGenerationTimeTitle);
            Controls.Add(chkRememberSettings);
            Controls.Add(lblPasswordTitle);
            Controls.Add(lblUserIDTitle);
            Controls.Add(lblDatabasesTitle);
            Controls.Add(lblServerTitle);
            Controls.Add(lblSelecteDatabaseEngineTitle);
            Controls.Add(btnConnect);
            Controls.Add(txtServer);
            Controls.Add(cbDatabases);
            Controls.Add(txtPassword);
            Controls.Add(txtUserID);
            Controls.Add(cbDatabaseEngines);
            Controls.Add(btnGenerate);
            Controls.Add(prGenerationProgress);
            Font = new Font("Tahoma", 19F);
            ForeColor = Color.FromArgb(246, 246, 246);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(6);
            Name = "frmMainScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Load += frmMainScreen_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbDatabaseEngines;
        private TextBox txtUserID;
        private TextBox txtPassword;
        private ComboBox cbDatabases;
        private TextBox txtServer;
        private Button btnConnect;
        private Label lblSelecteDatabaseEngineTitle;
        private Label lblServerTitle;
        private Label lblDatabasesTitle;
        private Label lblUserIDTitle;
        private Label lblPasswordTitle;
        private Button btnGenerate;
        private SaveFileDialog sfdDataAccessLayer;
        private Krypton.Toolkit.KryptonProgressBar prGenerationProgress;
        private CheckBox chkRememberSettings;
        private SaveFileDialog sfdBusinessLayer;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Label lblGenerationTimeTitle;
        private Label lblGenerationTime;
    }
}
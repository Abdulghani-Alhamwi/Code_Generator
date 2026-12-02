using CodeGenerator_Business;
using CodeGenerator_Engine;
using System;
using System.Data;
using System.Diagnostics;
using Utility_Library;

namespace Code_Generator
{
    public partial class frmMainScreen : Form
    {
        public frmMainScreen()
        {
            InitializeComponent();
        }

        private void frmMainScreen_Load(object sender, EventArgs e)
        {
            cbDatabaseEngines.Items.AddRange(new object[] { "SQL Server", "SQLite" });
            cbDatabaseEngines.SelectedIndex = 0;

            ConnectionSettings? SavedConnectionSettings = ConnectionSettings.GetSavedConnectionSettings();

            if(SavedConnectionSettings != null)
            {
                txtServer.Text = SavedConnectionSettings.ServerName;
                txtUserID.Text = SavedConnectionSettings.UserID;
                txtPassword.Text = SavedConnectionSettings.Password;

                btnConnect.TabIndex = 0;
                cbDatabaseEngines.TabIndex = 7;
            }

        }

        private bool AddDatabasesToComboBox()
        {
            DataTable? DataSource = clsSQLServerManager.GetAllDatabases();

            if (DataSource != null)
            {
                foreach (DataRow row in DataSource.Rows)
                {
                    cbDatabases.Items.Add(row["name"]);
                }

                return true;
            }

            else
                return false;
        }

        private class ConnectionSettings
        {
            public string ServerName { get; set; }
            public string DatabaseName { get; set; }
            public string UserID { get; set; }
            public string Password { get; set; }

            private const string _ServerNameCredential = "ServerName";
            private const string _DatabaseNameCredential = "DatabaseName";
            private const string _UserIDCredential = "UserID";
            private const string _PasswordCredential = "Password";

            public ConnectionSettings(string ServerName,string DatabaseName,string UserID,string Password)
            {
                this.ServerName = ServerName;
                this.DatabaseName = DatabaseName;
                this.UserID = UserID;
                this.Password = Password;
            }

            public void SaveConnectionSettings()
            {
                clsCryptography.CredentialManager.StoreCredential(_ServerNameCredential, ServerName);
                clsCryptography.CredentialManager.StoreCredential(_DatabaseNameCredential, DatabaseName);
                clsCryptography.CredentialManager.StoreCredential(_UserIDCredential, UserID);
                clsCryptography.CredentialManager.StoreCredential(_PasswordCredential, Password);
            }

            public static ConnectionSettings? GetSavedConnectionSettings()
            {
                string ServerName = clsCryptography.CredentialManager.GetStoredCredential(_ServerNameCredential);
                string DatabaseName = clsCryptography.CredentialManager.GetStoredCredential(_DatabaseNameCredential);
                string UserID = clsCryptography.CredentialManager.GetStoredCredential(_UserIDCredential);
                string Password = clsCryptography.CredentialManager.GetStoredCredential(_PasswordCredential);

                if (ServerName != null)
                    return new ConnectionSettings(ServerName, DatabaseName, UserID, Password);
                else
                    return null;
            }

            public static bool IsThereSavedSettings()
            {
                return clsCryptography.CredentialManager.GetStoredCredential(_ServerNameCredential) != null;
            }

            public static void DeleteSavedSettings()
            {
                if (IsThereSavedSettings())
                {
                    clsCryptography.CredentialManager.DeleteStoredCredential(_ServerNameCredential);
                    clsCryptography.CredentialManager.DeleteStoredCredential(_DatabaseNameCredential);
                    clsCryptography.CredentialManager.DeleteStoredCredential(_UserIDCredential);
                    clsCryptography.CredentialManager.DeleteStoredCredential(_PasswordCredential);
                }
            }
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (txtServer.Text.Trim() == "" || txtUserID.Text.Trim() == "" || txtPassword.Text.Trim() == "")
                return;

            string MasterDatabaseName = "master";

            clsCodeGenerationManager.SetConnectionString(txtServer.Text, MasterDatabaseName, txtUserID.Text, txtPassword.Text);

            if (AddDatabasesToComboBox())
            {
                if (chkRememberSettings.Checked)
                {
                    ConnectionSettings Settings = new ConnectionSettings(txtServer.Text.Trim(), MasterDatabaseName, txtUserID.Text.Trim(), txtPassword.Text.Trim());
                    Settings.SaveConnectionSettings();
                }

                else
                {
                    ConnectionSettings.DeleteSavedSettings();
                }

                btnConnect.Visible = false;
                lblDatabasesTitle.Visible = true;
                cbDatabases.Visible = true;
                btnGenerate.Visible = true;
                btnGenerate.Focus();
            }

            else
            {
                MessageBox.Show("Failed To Connect\nMake sure that the configurations are correct!", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void cbDatabaseEngines_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbDatabaseEngines.SelectedItem?.ToString() == "SQL Server")
            {
                lblServerTitle.Visible = true;
                txtServer.Visible = true;
                lblUserIDTitle.Visible = true;
                txtUserID.Visible = true;
                lblPasswordTitle.Visible = true;
                txtPassword.Visible = true;
                chkRememberSettings.Visible = true;
                btnConnect.Visible = true;
            }
        }

        private clsCodeGenerationManager _CodeGenerator;
        private async Task<bool> GenerateLayers()
        {
            sfdDataAccessLayer.Title = "Choose Data Access class library project name and directory";

            if (sfdDataAccessLayer.ShowDialog() != DialogResult.OK)
                return false;

            prGenerationProgress.Visible = true;

            sfdBusinessLayer.Title = "Choose business class library project name and directory";

            if (sfdBusinessLayer.ShowDialog() != DialogResult.OK)
                return false;

            clsCodeGenerationManager.enDatabaseEngine DatabaseEngine = (cbDatabaseEngines.SelectedItem?.ToString() == "SQL Server") ? clsCodeGenerationManager.enDatabaseEngine.SQLServer : clsCodeGenerationManager.enDatabaseEngine.SQLite;

            _CodeGenerator = new clsCodeGenerationManager(sfdDataAccessLayer.FileName, sfdBusinessLayer.FileName
                , clsVisualStudioManager.enDotNetVersion.Net10_0, DatabaseEngine, cbDatabases.SelectedItem?.ToString());

            return await _CodeGenerator.GenerateDataAccessLayer() && await _CodeGenerator.GenerateBusinessLayer();
        }

        private async void btnGenerate_Click(object sender, EventArgs e)
        {
            btnGenerate.Visible = false;
            Stopwatch watch = new Stopwatch();
            watch.Start();

            if (await GenerateLayers())
            {
                watch.Stop();
                prGenerationProgress.Visible = false;

                lblGenerationTime.Text = watch.Elapsed.Seconds + " seconds";
                lblGenerationTimeTitle.Visible = true;
                lblGenerationTime.Visible = true;

                MessageBox.Show("Layers Generated Successfully!", "Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (MessageBox.Show("Do you want to launch generated solution!", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    _CodeGenerator.RunSolution();
            }
            
            else
            {
                prGenerationProgress.Visible = false;
                btnGenerate.Visible = true;
            }
        }
    }
}

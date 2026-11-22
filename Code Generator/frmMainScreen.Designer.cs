namespace Code_Generator
{
    partial class frmMainScreen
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
            btnCreateSolution = new Button();
            svgSolutionOutPutDirectory = new SaveFileDialog();
            btnCreateClassLibraryProject = new Button();
            SuspendLayout();
            // 
            // btnCreateSolution
            // 
            btnCreateSolution.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCreateSolution.Location = new Point(200, 645);
            btnCreateSolution.Margin = new Padding(6);
            btnCreateSolution.Name = "btnCreateSolution";
            btnCreateSolution.Size = new Size(301, 66);
            btnCreateSolution.TabIndex = 0;
            btnCreateSolution.Text = "Create Solution";
            btnCreateSolution.UseVisualStyleBackColor = true;
            btnCreateSolution.Click += btnCreateSolution_Click;
            // 
            // btnCreateClassLibraryProject
            // 
            btnCreateClassLibraryProject.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCreateClassLibraryProject.Location = new Point(686, 645);
            btnCreateClassLibraryProject.Margin = new Padding(6);
            btnCreateClassLibraryProject.Name = "btnCreateClassLibraryProject";
            btnCreateClassLibraryProject.Size = new Size(366, 66);
            btnCreateClassLibraryProject.TabIndex = 1;
            btnCreateClassLibraryProject.Text = "Create Class Library Project";
            btnCreateClassLibraryProject.UseVisualStyleBackColor = true;
            btnCreateClassLibraryProject.Click += btnCreateClassLibraryProject_Click;
            // 
            // frmMainScreen
            // 
            AutoScaleDimensions = new SizeF(13F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlText;
            ClientSize = new Size(1330, 786);
            Controls.Add(btnCreateClassLibraryProject);
            Controls.Add(btnCreateSolution);
            Font = new Font("Tahoma", 18F);
            Margin = new Padding(6);
            Name = "frmMainScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnCreateSolution;
        private SaveFileDialog svgSolutionOutPutDirectory;
        private Button btnCreateClassLibraryProject;
    }
}

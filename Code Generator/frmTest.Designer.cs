namespace Code_Generator
{
    partial class frmTest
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
            svgSolutionOutPutDirectory = new SaveFileDialog();
            btnGenerate = new Button();
            button1 = new Button();
            openFileDialog1 = new OpenFileDialog();
            SuspendLayout();
            // 
            // btnGenerate
            // 
            btnGenerate.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerate.Location = new Point(42, 569);
            btnGenerate.Margin = new Padding(6);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(478, 66);
            btnGenerate.TabIndex = 1;
            btnGenerate.Text = "Generate Business And Data Access";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnCreateClassLibraryProject_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(648, 569);
            button1.Margin = new Padding(6);
            button1.Name = "button1";
            button1.Size = new Size(478, 66);
            button1.TabIndex = 2;
            button1.Text = "Generate code";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // frmMainScreen
            // 
            AutoScaleDimensions = new SizeF(13F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlText;
            ClientSize = new Size(1330, 786);
            Controls.Add(button1);
            Controls.Add(btnGenerate);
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
        private Button btnGenerate;
        private Button button1;
        private OpenFileDialog openFileDialog1;
    }
}

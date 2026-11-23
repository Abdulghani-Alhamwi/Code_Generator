using CodeGenerator_Engine;

namespace Code_Generator
{
    public partial class frmMainScreen : Form
    {
        public frmMainScreen()
        {
            InitializeComponent();
        }

        private void btnCreateSolution_Click(object sender, EventArgs e)
        {
            //if (svgSolutionOutPutDirectory.ShowDialog() == DialogResult.OK)
            //{
            //    FileInfo fileInfo = new FileInfo(svgSolutionOutPutDirectory.FileName);

            //    if (clsTableSchemaHandler.CreateSolution(fileInfo.Name
            //        , clsTableSchemaHandler.enSolutionExtension.sln, fileInfo.DirectoryName))
            //        this.BackColor = Color.DarkGreen;
            //}
        }

        private void btnCreateClassLibraryProject_Click(object sender, EventArgs e)
        {
            svgSolutionOutPutDirectory.Title = "Choose business class library project name and directory";

            if (svgSolutionOutPutDirectory.ShowDialog() != DialogResult.OK)
                return;

            FileInfo NewClassLibrayPathInfo = new FileInfo(svgSolutionOutPutDirectory.FileName);

            if (clsTableSchemaHandler.GenerateClassLibraryProject(NewClassLibrayPathInfo.Name,clsTableSchemaHandler.enDotNetVersion.Net10_0
                , NewClassLibrayPathInfo.DirectoryName))

                btnGenerate.BackColor = Color.DarkGreen;
            else
                btnGenerate.BackColor = Color.DarkRed;


            svgSolutionOutPutDirectory.Title = "Choose Data Access class library project name and directory";

            if (svgSolutionOutPutDirectory.ShowDialog() != DialogResult.OK)
                return;

            NewClassLibrayPathInfo = new FileInfo(svgSolutionOutPutDirectory.FileName);

            if (clsTableSchemaHandler.GenerateClassLibraryProject(NewClassLibrayPathInfo.Name, clsTableSchemaHandler.enDotNetVersion.Net10_0
                , NewClassLibrayPathInfo.DirectoryName))

                this.BackColor = Color.DarkGreen;
            else
                this.BackColor = Color.DarkRed;
        }
    }
}

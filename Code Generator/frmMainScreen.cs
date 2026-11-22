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
            if (svgSolutionOutPutDirectory.ShowDialog() == DialogResult.OK)
            {
                FileInfo fileInfo = new FileInfo(svgSolutionOutPutDirectory.FileName);

                if (clsTableSchemaHandler.CreateSolution(fileInfo.Name
                    , clsTableSchemaHandler.enSolutionExtension.sln, fileInfo.DirectoryName))
                    this.BackColor = Color.DarkGreen;
            }
        }

        private void btnCreateClassLibraryProject_Click(object sender, EventArgs e)
        {
            svgSolutionOutPutDirectory.Title = "Choose existing solution path";
            if (svgSolutionOutPutDirectory.ShowDialog() != DialogResult.OK)
                return;

            FileInfo ExistedSolutionPathInfo = new FileInfo(svgSolutionOutPutDirectory.FileName);

            svgSolutionOutPutDirectory.Title = "Choose clas library";

            if (svgSolutionOutPutDirectory.ShowDialog() != DialogResult.OK)
                return;

            FileInfo NewClassLibrayPathInfo = new FileInfo(svgSolutionOutPutDirectory.FileName);

            if (clsTableSchemaHandler.CreateClassLibraryProject(NewClassLibrayPathInfo.Name, ExistedSolutionPathInfo.Name
                , clsTableSchemaHandler.enDotNetVersion.Net10_0
                , NewClassLibrayPathInfo.DirectoryName))

                btnCreateClassLibraryProject.BackColor = Color.DarkGreen;
            else
                btnCreateClassLibraryProject.BackColor = Color.DarkRed;
        }
    }
}

using CodeGenerator_Business;
using CodeGenerator_Engine;

namespace Code_Generator
{
    public partial class frmTest : Form
    {
        public frmTest()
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

        private async void btnCreateClassLibraryProject_Click(object sender, EventArgs e)
        {
            svgSolutionOutPutDirectory.Title = "Choose Data Access class library project name and directory";

            if (svgSolutionOutPutDirectory.ShowDialog() != DialogResult.OK)
                return;

            FileInfo NewClassLibrayPathInfo = new FileInfo(svgSolutionOutPutDirectory.FileName);

            if (await clsVisualStudioManager.GenerateClassLibraryProject(NewClassLibrayPathInfo.Name, clsVisualStudioManager.enDotNetVersion.Net10_0
                , NewClassLibrayPathInfo.DirectoryName ?? ""))
            {
                string DataAccessProjectDirectory = Path.Combine(NewClassLibrayPathInfo.DirectoryName ?? "", NewClassLibrayPathInfo.Name);

                if (!clsVisualStudioManager.DeleteClassFromProject("Class1", DataAccessProjectDirectory))
                    return;

                if (await clsVisualStudioManager.AddNewClassInsideProject("clsDriverData", DataAccessProjectDirectory))
                {

                    btnGenerate.BackColor = Color.DarkGreen;
                }
                else
                    btnGenerate.BackColor = Color.DarkRed;
            }

            svgSolutionOutPutDirectory.Title = "Choose business class library project name and directory";

            if (svgSolutionOutPutDirectory.ShowDialog() != DialogResult.OK)
                return;

            NewClassLibrayPathInfo = new FileInfo(svgSolutionOutPutDirectory.FileName);

            if (await clsVisualStudioManager.GenerateClassLibraryProject(NewClassLibrayPathInfo.Name, clsVisualStudioManager.enDotNetVersion.Net10_0
                , NewClassLibrayPathInfo.DirectoryName ?? ""))
            {
                string BusinessLayerProjectDirectory = Path.Combine(NewClassLibrayPathInfo.DirectoryName ?? "", NewClassLibrayPathInfo.Name);

                if (!clsVisualStudioManager.DeleteClassFromProject("Class1", BusinessLayerProjectDirectory))
                    return;

                if (await clsVisualStudioManager.AddNewClassInsideProject("clsDriver", BusinessLayerProjectDirectory))
                    this.BackColor = Color.DarkGreen;

                else
                    this.BackColor = Color.DarkRed;

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK)
                return;

            if (clsVisualStudioManager.GenerateCodeInProjectClass(openFileDialog1.FileName, "Hello"))
                this.BackColor = Color.DarkGreen;

            else
                this.BackColor = Color.DarkRed;
        }
    }
}

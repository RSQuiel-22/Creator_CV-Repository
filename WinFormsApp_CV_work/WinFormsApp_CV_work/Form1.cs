using WinFormsApp_CV_work.Creator_SECTIONS;

namespace WinFormsApp_CV_work
{
    public partial class CV_Creator_Form : Form
    {

        Creator_SECTIONS.PERSONAL personal_Sec = new Creator_SECTIONS.PERSONAL();
        Creator_SECTIONS.EDUCATION education_Sec = new Creator_SECTIONS.EDUCATION();
        Creator_SECTIONS.EXPERIENCE experience_Sec = new Creator_SECTIONS.EXPERIENCE();
        Creator_SECTIONS.SKILLS skills_Sec = new Creator_SECTIONS.SKILLS();
        Creator_SECTIONS.PROJECTS project_Sec = new Creator_SECTIONS.PROJECTS();
        Creator_SECTIONS.SUMMARY summary_Sec = new Creator_SECTIONS.SUMMARY();

        public CV_Creator_Form()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Section_lbl.Text = "Personal";

            Mainform_panel.Controls.Clear();
            Mainform_panel.Controls.Add(personal_Sec);
            personal_Sec.Dock = DockStyle.Fill;


        }

        private void Personal_bttn_Click(object sender, EventArgs e)
        {
            Section_lbl.Text = "Personal";
            Mainform_panel.Controls.Clear();
            Mainform_panel.Controls.Add(personal_Sec);
            personal_Sec.Dock = DockStyle.Fill;
        }

        private void Education_bttn_Click(object sender, EventArgs e)
        {
            Section_lbl.Text = "Education";
            Mainform_panel.Controls.Clear();
            Mainform_panel.Controls.Add(education_Sec);
            education_Sec.Dock = DockStyle.Fill;
        }

        private void Experience_bttn_Click(object sender, EventArgs e)
        {
            Section_lbl.Text = "Experience";
            Mainform_panel.Controls.Clear();
            Mainform_panel.Controls.Add(experience_Sec);
            experience_Sec.Dock = DockStyle.Fill;
        }

        private void Skills_bttn_Click(object sender, EventArgs e)
        {
            Section_lbl.Text = "Skills";
            Mainform_panel.Controls.Clear();
            Mainform_panel.Controls.Add(skills_Sec);
            skills_Sec.Dock = DockStyle.Fill;
        }

        private void Project_bttn_Click(object sender, EventArgs e)
        {
            Section_lbl.Text = "Projects";
            Mainform_panel.Controls.Clear();
            Mainform_panel.Controls.Add(project_Sec);
            project_Sec.Dock = DockStyle.Fill;
        }

        private void Summary_bttn_Click(object sender, EventArgs e)
        {
            Section_lbl.Text = "Summary";
            Mainform_panel.Controls.Clear();
            Mainform_panel.Controls.Add(summary_Sec);
            summary_Sec.Dock = DockStyle.Fill;

        }

        private void cuiButton1_Click(object sender, EventArgs e)
        {
            
        }
    }
}

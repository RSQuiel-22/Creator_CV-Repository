namespace WinFormsApp_CV_work
{
    partial class CV_Creator_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CV_Creator_Form));
            Appname_lb = new Label();
            Logo_Box = new PictureBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            Personal_bttn = new Button();
            Education_bttn = new Button();
            Experience_bttn = new Button();
            Skills_bttn = new Button();
            Project_bttn = new Button();
            Summary_bttn = new Button();
            Templatename_label = new Label();
            Mainform_panel = new CuoreUI.Controls.cuiPanel();
            Preview_panel = new CuoreUI.Controls.cuiPanel();
            Sidepanel = new CuoreUI.Controls.cuiPanel();
            Tips_lb = new Label();
            Section_lbl = new Label();
            Preview_lbl = new Label();
            cuiButton1 = new CuoreUI.Controls.cuiButton();
            ((System.ComponentModel.ISupportInitialize)Logo_Box).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            Sidepanel.SuspendLayout();
            SuspendLayout();
            // 
            // Appname_lb
            // 
            Appname_lb.AutoSize = true;
            Appname_lb.BackColor = Color.Transparent;
            Appname_lb.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Appname_lb.Location = new Point(35, 850);
            Appname_lb.Name = "Appname_lb";
            Appname_lb.Size = new Size(166, 31);
            Appname_lb.TabIndex = 3;
            Appname_lb.Text = "Flora Works CV";
            // 
            // Logo_Box
            // 
            Logo_Box.BackgroundImage = Properties.Resources._577112673_841970961753201_6380076590770753465_n;
            Logo_Box.BackgroundImageLayout = ImageLayout.Zoom;
            Logo_Box.Location = new Point(0, 850);
            Logo_Box.Name = "Logo_Box";
            Logo_Box.Size = new Size(35, 35);
            Logo_Box.TabIndex = 2;
            Logo_Box.TabStop = false;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.Transparent;
            flowLayoutPanel1.Controls.Add(Personal_bttn);
            flowLayoutPanel1.Controls.Add(Education_bttn);
            flowLayoutPanel1.Controls.Add(Experience_bttn);
            flowLayoutPanel1.Controls.Add(Skills_bttn);
            flowLayoutPanel1.Controls.Add(Project_bttn);
            flowLayoutPanel1.Controls.Add(Summary_bttn);
            flowLayoutPanel1.Location = new Point(0, 125);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(325, 625);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // Personal_bttn
            // 
            Personal_bttn.BackColor = Color.FromArgb(245, 246, 255);
            Personal_bttn.FlatAppearance.BorderColor = Color.White;
            Personal_bttn.FlatAppearance.BorderSize = 0;
            Personal_bttn.FlatAppearance.CheckedBackColor = Color.Transparent;
            Personal_bttn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            Personal_bttn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            Personal_bttn.FlatStyle = FlatStyle.Flat;
            Personal_bttn.Font = new Font("Segoe UI", 12F);
            Personal_bttn.Location = new Point(3, 3);
            Personal_bttn.Margin = new Padding(3, 3, 3, 18);
            Personal_bttn.Name = "Personal_bttn";
            Personal_bttn.Padding = new Padding(35, 0, 0, 0);
            Personal_bttn.RightToLeft = RightToLeft.No;
            Personal_bttn.Size = new Size(320, 83);
            Personal_bttn.TabIndex = 0;
            Personal_bttn.Text = "Personal";
            Personal_bttn.TextAlign = ContentAlignment.MiddleLeft;
            Personal_bttn.UseVisualStyleBackColor = false;
            Personal_bttn.Click += Personal_bttn_Click;
            // 
            // Education_bttn
            // 
            Education_bttn.BackColor = Color.FromArgb(245, 246, 255);
            Education_bttn.FlatAppearance.BorderColor = Color.White;
            Education_bttn.FlatAppearance.BorderSize = 0;
            Education_bttn.FlatAppearance.CheckedBackColor = Color.Transparent;
            Education_bttn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            Education_bttn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            Education_bttn.FlatStyle = FlatStyle.Flat;
            Education_bttn.Font = new Font("Segoe UI", 12F);
            Education_bttn.Location = new Point(3, 107);
            Education_bttn.Margin = new Padding(3, 3, 3, 18);
            Education_bttn.Name = "Education_bttn";
            Education_bttn.Padding = new Padding(35, 0, 0, 0);
            Education_bttn.RightToLeft = RightToLeft.No;
            Education_bttn.Size = new Size(320, 83);
            Education_bttn.TabIndex = 1;
            Education_bttn.Text = "Education";
            Education_bttn.TextAlign = ContentAlignment.MiddleLeft;
            Education_bttn.UseVisualStyleBackColor = false;
            Education_bttn.Click += Education_bttn_Click;
            // 
            // Experience_bttn
            // 
            Experience_bttn.BackColor = Color.FromArgb(245, 246, 255);
            Experience_bttn.FlatAppearance.BorderColor = Color.White;
            Experience_bttn.FlatAppearance.BorderSize = 0;
            Experience_bttn.FlatAppearance.CheckedBackColor = Color.Transparent;
            Experience_bttn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            Experience_bttn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            Experience_bttn.FlatStyle = FlatStyle.Flat;
            Experience_bttn.Font = new Font("Segoe UI", 12F);
            Experience_bttn.Location = new Point(3, 211);
            Experience_bttn.Margin = new Padding(3, 3, 3, 18);
            Experience_bttn.Name = "Experience_bttn";
            Experience_bttn.Padding = new Padding(35, 0, 0, 0);
            Experience_bttn.RightToLeft = RightToLeft.No;
            Experience_bttn.Size = new Size(320, 83);
            Experience_bttn.TabIndex = 2;
            Experience_bttn.Text = "Experience";
            Experience_bttn.TextAlign = ContentAlignment.MiddleLeft;
            Experience_bttn.UseVisualStyleBackColor = false;
            Experience_bttn.Click += Experience_bttn_Click;
            // 
            // Skills_bttn
            // 
            Skills_bttn.BackColor = Color.FromArgb(245, 246, 255);
            Skills_bttn.FlatAppearance.BorderColor = Color.White;
            Skills_bttn.FlatAppearance.BorderSize = 0;
            Skills_bttn.FlatAppearance.CheckedBackColor = Color.Transparent;
            Skills_bttn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            Skills_bttn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            Skills_bttn.FlatStyle = FlatStyle.Flat;
            Skills_bttn.Font = new Font("Segoe UI", 12F);
            Skills_bttn.Location = new Point(3, 315);
            Skills_bttn.Margin = new Padding(3, 3, 3, 18);
            Skills_bttn.Name = "Skills_bttn";
            Skills_bttn.Padding = new Padding(35, 0, 0, 0);
            Skills_bttn.RightToLeft = RightToLeft.No;
            Skills_bttn.Size = new Size(320, 83);
            Skills_bttn.TabIndex = 3;
            Skills_bttn.Text = "Skills";
            Skills_bttn.TextAlign = ContentAlignment.MiddleLeft;
            Skills_bttn.UseVisualStyleBackColor = false;
            Skills_bttn.Click += Skills_bttn_Click;
            // 
            // Project_bttn
            // 
            Project_bttn.BackColor = Color.FromArgb(245, 246, 255);
            Project_bttn.FlatAppearance.BorderColor = Color.White;
            Project_bttn.FlatAppearance.BorderSize = 0;
            Project_bttn.FlatAppearance.CheckedBackColor = Color.Transparent;
            Project_bttn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            Project_bttn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            Project_bttn.FlatStyle = FlatStyle.Flat;
            Project_bttn.Font = new Font("Segoe UI", 12F);
            Project_bttn.Location = new Point(3, 419);
            Project_bttn.Margin = new Padding(3, 3, 3, 18);
            Project_bttn.Name = "Project_bttn";
            Project_bttn.Padding = new Padding(35, 0, 0, 0);
            Project_bttn.RightToLeft = RightToLeft.No;
            Project_bttn.Size = new Size(320, 83);
            Project_bttn.TabIndex = 4;
            Project_bttn.Text = "Project";
            Project_bttn.TextAlign = ContentAlignment.MiddleLeft;
            Project_bttn.UseVisualStyleBackColor = false;
            Project_bttn.Click += Project_bttn_Click;
            // 
            // Summary_bttn
            // 
            Summary_bttn.BackColor = Color.FromArgb(245, 246, 255);
            Summary_bttn.FlatAppearance.BorderColor = Color.White;
            Summary_bttn.FlatAppearance.BorderSize = 0;
            Summary_bttn.FlatAppearance.CheckedBackColor = Color.Transparent;
            Summary_bttn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            Summary_bttn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            Summary_bttn.FlatStyle = FlatStyle.Flat;
            Summary_bttn.Font = new Font("Segoe UI", 12F);
            Summary_bttn.Location = new Point(3, 523);
            Summary_bttn.Margin = new Padding(3, 3, 3, 18);
            Summary_bttn.Name = "Summary_bttn";
            Summary_bttn.Padding = new Padding(35, 0, 0, 0);
            Summary_bttn.RightToLeft = RightToLeft.No;
            Summary_bttn.Size = new Size(320, 83);
            Summary_bttn.TabIndex = 5;
            Summary_bttn.Text = "Summary";
            Summary_bttn.TextAlign = ContentAlignment.MiddleLeft;
            Summary_bttn.UseVisualStyleBackColor = false;
            Summary_bttn.Click += Summary_bttn_Click;
            // 
            // Templatename_label
            // 
            Templatename_label.AutoSize = true;
            Templatename_label.BackColor = Color.Transparent;
            Templatename_label.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Templatename_label.Location = new Point(66, 50);
            Templatename_label.Name = "Templatename_label";
            Templatename_label.Size = new Size(192, 31);
            Templatename_label.TabIndex = 0;
            Templatename_label.Text = "TEMPLATE NAME\r\n";
            Templatename_label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Mainform_panel
            // 
            Mainform_panel.BackColor = Color.Transparent;
            Mainform_panel.Location = new Point(350, 75);
            Mainform_panel.Name = "Mainform_panel";
            Mainform_panel.OutlineThickness = 1F;
            Mainform_panel.PanelColor = Color.FromArgb(245, 246, 255);
            Mainform_panel.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            Mainform_panel.Rounding = new Padding(25);
            Mainform_panel.Size = new Size(675, 775);
            Mainform_panel.TabIndex = 1;
            // 
            // Preview_panel
            // 
            Preview_panel.BackColor = Color.Transparent;
            Preview_panel.Location = new Point(1050, 75);
            Preview_panel.Name = "Preview_panel";
            Preview_panel.OutlineThickness = 1F;
            Preview_panel.PanelColor = Color.FromArgb(245, 246, 255);
            Preview_panel.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            Preview_panel.Rounding = new Padding(25);
            Preview_panel.Size = new Size(525, 770);
            Preview_panel.TabIndex = 2;
            // 
            // Sidepanel
            // 
            Sidepanel.Controls.Add(flowLayoutPanel1);
            Sidepanel.Controls.Add(Appname_lb);
            Sidepanel.Controls.Add(Templatename_label);
            Sidepanel.Controls.Add(Logo_Box);
            Sidepanel.Dock = DockStyle.Left;
            Sidepanel.Location = new Point(0, 0);
            Sidepanel.Name = "Sidepanel";
            Sidepanel.OutlineThickness = 1F;
            Sidepanel.PanelColor = Color.FromArgb(245, 246, 255);
            Sidepanel.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            Sidepanel.Rounding = new Padding(8);
            Sidepanel.Size = new Size(325, 903);
            Sidepanel.TabIndex = 4;
            // 
            // Tips_lb
            // 
            Tips_lb.AutoSize = true;
            Tips_lb.BackColor = Color.Transparent;
            Tips_lb.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Tips_lb.ForeColor = Color.FromArgb(74, 169, 89);
            Tips_lb.Location = new Point(1075, 875);
            Tips_lb.Name = "Tips_lb";
            Tips_lb.Size = new Size(498, 20);
            Tips_lb.TabIndex = 5;
            Tips_lb.Text = "Tip: Use action verbs like “Developed” or “Led” in your experience section.";
            // 
            // Section_lbl
            // 
            Section_lbl.AutoSize = true;
            Section_lbl.BackColor = Color.Transparent;
            Section_lbl.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Section_lbl.Location = new Point(350, 25);
            Section_lbl.Name = "Section_lbl";
            Section_lbl.Size = new Size(122, 38);
            Section_lbl.TabIndex = 6;
            Section_lbl.Text = "Personal";
            Section_lbl.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Preview_lbl
            // 
            Preview_lbl.AutoSize = true;
            Preview_lbl.BackColor = Color.Transparent;
            Preview_lbl.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Preview_lbl.Location = new Point(1250, 25);
            Preview_lbl.Name = "Preview_lbl";
            Preview_lbl.Size = new Size(113, 38);
            Preview_lbl.TabIndex = 7;
            Preview_lbl.Text = "Preview";
            Preview_lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cuiButton1
            // 
            cuiButton1.CheckButton = false;
            cuiButton1.Checked = false;
            cuiButton1.CheckedBackground = Color.FromArgb(255, 106, 0);
            cuiButton1.CheckedForeColor = Color.White;
            cuiButton1.CheckedImageTint = Color.White;
            cuiButton1.CheckedOutline = Color.FromArgb(255, 106, 0);
            cuiButton1.Content = "Next";
            cuiButton1.DialogResult = DialogResult.None;
            cuiButton1.Font = new Font("Microsoft Sans Serif", 9.75F);
            cuiButton1.ForeColor = Color.Black;
            cuiButton1.HoverBackground = Color.White;
            cuiButton1.HoverForeColor = Color.Black;
            cuiButton1.HoverImageTint = Color.White;
            cuiButton1.HoverOutline = Color.FromArgb(32, 128, 128, 128);
            cuiButton1.Image = null;
            cuiButton1.ImageAutoCenter = true;
            cuiButton1.ImageExpand = new Point(0, 0);
            cuiButton1.ImageOffset = new Point(0, 0);
            cuiButton1.Location = new Point(850, 850);
            cuiButton1.Name = "cuiButton1";
            cuiButton1.NormalBackground = Color.FromArgb(136, 116, 249);
            cuiButton1.NormalForeColor = Color.Black;
            cuiButton1.NormalImageTint = Color.White;
            cuiButton1.NormalOutline = Color.FromArgb(64, 128, 128, 128);
            cuiButton1.OutlineThickness = 1F;
            cuiButton1.PressedBackground = Color.WhiteSmoke;
            cuiButton1.PressedForeColor = Color.FromArgb(32, 32, 32);
            cuiButton1.PressedImageTint = Color.White;
            cuiButton1.PressedOutline = Color.FromArgb(64, 128, 128, 128);
            cuiButton1.Rounding = new Padding(8);
            cuiButton1.Size = new Size(177, 40);
            cuiButton1.TabIndex = 9;
            cuiButton1.TextAlignment = StringAlignment.Center;
            cuiButton1.TextOffset = new Point(0, 0);
            cuiButton1.Click += cuiButton1_Click;
            // 
            // CV_Creator_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Personal;
            ClientSize = new Size(1582, 903);
            Controls.Add(cuiButton1);
            Controls.Add(Preview_lbl);
            Controls.Add(Section_lbl);
            Controls.Add(Tips_lb);
            Controls.Add(Sidepanel);
            Controls.Add(Preview_panel);
            Controls.Add(Mainform_panel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CV_Creator_Form";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CV Creator";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)Logo_Box).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            Sidepanel.ResumeLayout(false);
            Sidepanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label Templatename_label;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button Personal_bttn;
        private Button Education_bttn;
        private Button Experience_bttn;
        private Button Skills_bttn;
        private Button Project_bttn;
        private Button Summary_bttn;
        private CuoreUI.Controls.cuiPanel Mainform_panel;
        private CuoreUI.Controls.cuiPanel Preview_panel;
        private Label Appname_lb;
        private PictureBox Logo_Box;
        private CuoreUI.Controls.cuiPanel Sidepanel;
        private Label Tips_lb;
        private Label Section_lbl;
        private Label Preview_lbl;
        private CuoreUI.Controls.cuiButton cuiButton1;
    }
}

namespace ProjectSchedule.Forms
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuStripMain = new System.Windows.Forms.MenuStrip();
            this.spravochnikiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.auditoriumsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.studentGroupsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.teachersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.disciplinesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.operaciiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.curriculumsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.schedulesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.otchetyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.wordReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.excelReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pdfReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStripMain.SuspendLayout();
            this.SuspendLayout();

            // menuStripMain
            this.menuStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.spravochnikiToolStripMenuItem,
            this.operaciiToolStripMenuItem,
            this.otchetyToolStripMenuItem});
            this.menuStripMain.Location = new System.Drawing.Point(0, 0);
            this.menuStripMain.Name = "menuStripMain";
            this.menuStripMain.Size = new System.Drawing.Size(800, 24);
            this.menuStripMain.TabIndex = 0;
            this.menuStripMain.Text = "menuStripMain";

            // spravochnikiToolStripMenuItem
            this.spravochnikiToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.auditoriumsToolStripMenuItem,
            this.studentGroupsToolStripMenuItem,
            this.teachersToolStripMenuItem,
            this.disciplinesToolStripMenuItem});
            this.spravochnikiToolStripMenuItem.Name = "spravochnikiToolStripMenuItem";
            this.spravochnikiToolStripMenuItem.Size = new System.Drawing.Size(94, 20);
            this.spravochnikiToolStripMenuItem.Text = "Справочники";

            // auditoriumsToolStripMenuItem
            this.auditoriumsToolStripMenuItem.Name = "auditoriumsToolStripMenuItem";
            this.auditoriumsToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.auditoriumsToolStripMenuItem.Text = "Аудитории";
            this.auditoriumsToolStripMenuItem.Click += new System.EventHandler(this.AuditoriumsMenuItem_Click);

            // studentGroupsToolStripMenuItem
            this.studentGroupsToolStripMenuItem.Name = "studentGroupsToolStripMenuItem";
            this.studentGroupsToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.studentGroupsToolStripMenuItem.Text = "Группы";
            this.studentGroupsToolStripMenuItem.Click += new System.EventHandler(this.StudentGroupsMenuItem_Click);

            // teachersToolStripMenuItem
            this.teachersToolStripMenuItem.Name = "teachersToolStripMenuItem";
            this.teachersToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.teachersToolStripMenuItem.Text = "Преподаватели";
            this.teachersToolStripMenuItem.Click += new System.EventHandler(this.TeachersMenuItem_Click);

            // disciplinesToolStripMenuItem
            this.disciplinesToolStripMenuItem.Name = "disciplinesToolStripMenuItem";
            this.disciplinesToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.disciplinesToolStripMenuItem.Text = "Дисциплины";
            this.disciplinesToolStripMenuItem.Click += new System.EventHandler(this.DisciplinesMenuItem_Click);

            // operaciiToolStripMenuItem
            this.operaciiToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.curriculumsToolStripMenuItem,
            this.schedulesToolStripMenuItem});
            this.operaciiToolStripMenuItem.Name = "operaciiToolStripMenuItem";
            this.operaciiToolStripMenuItem.Size = new System.Drawing.Size(77, 20);
            this.operaciiToolStripMenuItem.Text = "Операции";

            // curriculumsToolStripMenuItem
            this.curriculumsToolStripMenuItem.Name = "curriculumsToolStripMenuItem";
            this.curriculumsToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.curriculumsToolStripMenuItem.Text = "Учебный план";
            this.curriculumsToolStripMenuItem.Click += new System.EventHandler(this.CurriculumsMenuItem_Click);

            // schedulesToolStripMenuItem
            this.schedulesToolStripMenuItem.Name = "schedulesToolStripMenuItem";
            this.schedulesToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.schedulesToolStripMenuItem.Text = "Расписание";
            this.schedulesToolStripMenuItem.Click += new System.EventHandler(this.SchedulesMenuItem_Click);

            // otchetyToolStripMenuItem
            this.otchetyToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.wordReportToolStripMenuItem,
            this.excelReportToolStripMenuItem,
            this.pdfReportToolStripMenuItem});
            this.otchetyToolStripMenuItem.Name = "otchetyToolStripMenuItem";
            this.otchetyToolStripMenuItem.Size = new System.Drawing.Size(63, 20);
            this.otchetyToolStripMenuItem.Text = "Отчеты";

            // wordReportToolStripMenuItem
            this.wordReportToolStripMenuItem.Name = "wordReportToolStripMenuItem";
            this.wordReportToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.wordReportToolStripMenuItem.Text = "Справочники в Word";
            this.wordReportToolStripMenuItem.Click += new System.EventHandler(this.WordReportMenuItem_Click);

            // excelReportToolStripMenuItem
            this.excelReportToolStripMenuItem.Name = "excelReportToolStripMenuItem";
            this.excelReportToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.excelReportToolStripMenuItem.Text = "Расписание в Excel";
            this.excelReportToolStripMenuItem.Click += new System.EventHandler(this.ExcelReportMenuItem_Click);

            // pdfReportToolStripMenuItem
            this.pdfReportToolStripMenuItem.Name = "pdfReportToolStripMenuItem";
            this.pdfReportToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.pdfReportToolStripMenuItem.Text = "Диаграмма в PDF";
            this.pdfReportToolStripMenuItem.Click += new System.EventHandler(this.PdfReportMenuItem_Click);

            // FormMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStripMain);
            this.MainMenuStrip = this.menuStripMain;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Расписание занятий";
            this.menuStripMain.ResumeLayout(false);
            this.menuStripMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripMain;
        private System.Windows.Forms.ToolStripMenuItem spravochnikiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem auditoriumsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem studentGroupsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem teachersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem disciplinesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem operaciiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem curriculumsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem schedulesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem otchetyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem wordReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem excelReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pdfReportToolStripMenuItem;
    }
}
using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

// عمو تشات
namespace StudentAttendanceSys.Reports.AdminReports.StudentReports
{
    public partial class AllStudentsWithDepartmentsForm : Form
    {
        private ReportDocument rpt;
        public AllStudentsWithDepartmentsForm()
        {
            InitializeComponent();
        }

        private void AllStudentsWithDepartmentsForm_Load(object sender, EventArgs e)
        {
            string reportFileName = "AllStudentsWithDepartments.rpt";
            string reportFolder = Path.Combine("reports", "AdminReports", "StudentReports");

            string reportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, reportFolder, reportFileName);

            if (!File.Exists(reportPath))
            {
                MessageBox.Show("ملف التقرير غير موجود:\n" + reportPath);
                return;
            }

            try
            {
                rpt = new ReportDocument();
                rpt.Load(reportPath);

                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تحميل التقرير:\n" + ex.Message);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (rpt != null)
            {
                rpt.Close();
                rpt.Dispose();
            }
        }
    }
}

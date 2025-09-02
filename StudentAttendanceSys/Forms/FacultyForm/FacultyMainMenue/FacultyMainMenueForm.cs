using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentAttendanceSys.Utils;

namespace StudentAttendanceSys.Forms.FacultyForm.FacultyMainMenue
{
    public partial class FacultyMainMenueForm : Form
    {
        int doctorId;
        public FacultyMainMenueForm(int doctorID,string doctorName)
        {
            InitializeComponent();
            doctorId = doctorID;
            UserName.Text = doctorName;
            btn_atendance_Click(null, null);
        }

        private void btn_atendance_Click(object sender, EventArgs e)
        {
            container.Controls.Clear();
            mainControl c = new mainControl(doctorId);
            c.Size = container.Size;
            container.Controls.Add(c);

        }

        private void FacultyMainMenueForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!ExitService.ConfirmExit())
            {
                e.Cancel = true;
            }
        }

        private void btn_signOut_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}

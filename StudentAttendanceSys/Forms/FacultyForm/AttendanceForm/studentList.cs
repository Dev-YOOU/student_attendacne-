using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentAttendanceSys.Models;

namespace StudentAttendanceSys.Forms.FacultyForm.AttendanceForm
{
    public partial class studentList : UserControl
    {
        public Student StudentData { get; private set; }
        public string studnetNote { get; set; }
        public bool IsPresent
        {
            get { return Present.Checked; }
        }
        public studentList(Student s)
        {
            StudentData = s;
            InitializeComponent();
            lbl_studentID.Text = s.StudentId.ToString();
            lbl_studentName.Text = s.StudentName;
            lbl_studentDepartment.Text = s.DepartmentName;
            Present.Checked = false; // افتراضي
            studnetNote = Note.Text;
        }
        
    }
}

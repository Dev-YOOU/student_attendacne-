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

namespace StudentAttendanceSys.Forms.FacultyForm.FacultyMainMenue
{
    public partial class CourseList : UserControl
    {
        private int id;
        public event EventHandler<int> CourseClicked;
        public CourseList(doctorCourses course)
        {
            
            InitializeComponent();
            CourseName.Text = course.CourseName;
            id = course.CourseID;
            DepartmentName.Text = "";
            foreach(var department in course.Departments)
                DepartmentName.Text += department+"\n";

            this.Click += CourseList_Click;
            foreach (Control ctrl in this.Controls) // لجعل الضغط على أي عنصر داخلي يعمل أيضاً
                ctrl.Click += CourseList_Click;
        }
        public void CourseList_Click(object sender, EventArgs e)
        {
            CourseClicked?.Invoke(this, id);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentAttendanceSys.Models
{
   public class doctorCourses
    {
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public List<string> Departments { get; set; }

        public doctorCourses(int courseId, string courseName, List<string> departments)
        {
            CourseID = courseId;
            CourseName = courseName;
            Departments = departments;
        }
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentAttendanceSys.Models
{
    public class Course
    {
        public int CourseId { get; }
        public string CourseName { get; }
        public string CourseCode { get; }
        public int DoctorId { get; }
        public string UserFullName { get; }
        public int DepartmentId { get; }
        public string DepartmentName { get; }

        public Course(int courseId, string courseName, string courseCode, int doctorId, string userFullName, int departmentId, string departmentName)
        {
            CourseId = courseId;
            CourseName = courseName;
            CourseCode = courseCode;
            DoctorId = doctorId;
            UserFullName = userFullName;
            DepartmentId = departmentId;
            DepartmentName = departmentName;
        }

        public Course(int courseId, string courseName)
        {
            CourseId = courseId;
            CourseName = courseName;
        }
    }
}


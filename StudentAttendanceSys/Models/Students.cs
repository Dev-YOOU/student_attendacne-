using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentAttendanceSys.Models
{
    public class Student
    {
        public int StudentId { get; }
        public string StudentName { get; }
        public int DepartmentId { get; }
        public string DepartmentName { get; set; }

        public Student(int studentId, string studentName, int departmentId, string departmentName)
        {
            StudentId = studentId;
            StudentName = studentName;
            DepartmentId = departmentId;
            DepartmentName = departmentName;
        }

        public Student(int studentId, string studentName, int departmentId)
        {
            StudentId = studentId;
            StudentName = studentName;
            DepartmentId = departmentId;
        }

    }
}


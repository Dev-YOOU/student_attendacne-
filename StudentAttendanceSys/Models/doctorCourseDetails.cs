using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentAttendanceSys.Models
{
    public class doctorCourseDetails
    {
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public List<string> Departments { get; set; }
        public int StudentCount { get; set; }
        public List<LectureInfo> Lectures { get; set; }
    }

    public class LectureInfo
    {
        public int LectureID { get; set; }
        public int LectureNumber { get; set; }
        public DateTime Date { get; set; }
    }

}

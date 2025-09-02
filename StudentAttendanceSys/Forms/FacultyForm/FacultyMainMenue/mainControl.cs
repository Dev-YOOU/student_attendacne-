using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentAttendanceSys.Services;
using StudentAttendanceSys.Models;
using StudentAttendanceSys.Forms.FacultyForm.AttendanceForm;
using StudentAttendanceSys.Utils;

namespace StudentAttendanceSys.Forms.FacultyForm.FacultyMainMenue
{
    public partial class mainControl : UserControl
    {
        List<doctorCourses> courses;
        doctorCourseDetails courseDetails;
        
        
        int lastLectureNumber;
        int lastLectureId;
        public mainControl(int doctorID)
        {
            DoctorService doc = new DoctorService();
            courses = doc.GetRelatiedCourses(doctorID);
            
            InitializeComponent();
            CourseList c;
            foreach (var course in courses)
            {   
               c = new CourseList(course);
                c.CourseClicked += CourseList_CourseClicked;
                pf_courses.Controls.Add(c);
                
            }
            ApplyStyle.DataGridViewStyle(lectures_dataview);
        }
        private void CourseList_CourseClicked(object sender, int courseId)
        {
            
            lectures_dataview.Controls.Clear();
            courseDetails = new DoctorService().GetCourseDetails(courseId);
            lbl_courseID.Text = " رقم الكورس" + courseDetails.CourseID.ToString();
            lbl_studnetCount.Text = "عدد الطلاب "+courseDetails.StudentCount.ToString();
            lbl_courseCode.Text = " كود الكورس "+courseDetails.CourseCode;
            lbl_courseName.Text =  courseDetails.CourseName;
            lbl_departments.Text = "";
            foreach (var department in courseDetails.Departments)
                lbl_departments.Text += department+" ";
            lectures_dataview.DataSource=courseDetails.Lectures;
            (lastLectureId,lastLectureNumber) = lastLecture_number(courseDetails.Lectures);
            //قد تحصل هنا مشكلة وهي عند الضغط على زر الاضافة ولم يتم الضغط مسبقا على زر الكورس 

        }

        //i used this aproch insted of the query
        //because the lectures count will not be alot, and don't want to over use the database 
        private (int,int) lastLecture_number(List<LectureInfo> lectures)
        {
            int previous_num = 0;
            int previous_Id = 0;
            foreach (LectureInfo l in lectures)
            {
                if (l.LectureNumber > previous_num)
                {
                    //اذا كان رقم المحاضرة اكبر رقم اعيده مع الايدي 

                    previous_num = l.LectureNumber;
                    previous_Id = l.LectureID;
                }

            }
            return (previous_Id+1, previous_num+1);
        }

        private void Btn_addLec_Click(object sender, EventArgs e)
        {
            // هنا لا يجب على ارسال كل تفاصيل الكورس ولكن مؤقتا 
            Attendance attendanceForm=new Attendance(courseDetails,lastLectureId,lastLectureNumber, DateTime.Now);
            attendanceForm.ShowDialog();
            // done اولا يستقبل اخر رقم للمحاضرة 
            // done وبعدها يستدعي واجهه التحضير 
            // done يرسل للواجه كلا من  عدد الطلاب والقسم واسم الكورس وكود الكورس وتاريخ اليوم رقم المحاضرة
            //  ينتظر الواجهه لما تقفل ويحدث الواجهه 


        }


    }
}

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
using StudentAttendanceSys.Services;

namespace StudentAttendanceSys.Forms.FacultyForm.AttendanceForm
{
    public partial class Attendance : Form
    {
        List<Student> students ;
        studentList s;
        int lectureId;
        DoctorService doc;

        public Attendance(doctorCourseDetails courseDetails, int lastLectureId,int  lastLectureNumber, DateTime time)
        {
            // geting students from the servies
             doc = new DoctorService();
            students = doc.GetStudents(courseDetails.CourseID);
            lectureId = lastLectureId;

            InitializeComponent();
            lbl_studnetCount.Text = "عدد الطلاب: "+ courseDetails.StudentCount.ToString();
            lbl_courseCode.Text = courseDetails.CourseCode;
            lbl_courseName.Text = courseDetails.CourseName;
            lbl_departments.Text = "";
            foreach (var department in courseDetails.Departments)
                lbl_departments.Text += department + " ";
            lbl_Date.Text = time.ToString();
            lbl_header.Text= "المحاضرة رقم " + lastLectureNumber.ToString()  ;

            
            foreach (var student in students)
            {
                s = new studentList(student);
                fp_Students.Controls.Add(s);
            }
        }

        private void Btn_addLec_Click(object sender, EventArgs e)
        {
            //here might be a problome because i used the id based on it's previous not from the database

            foreach (Control ctrl in fp_Students.Controls)
            {
                if (ctrl is studentList studentCtrl)
                {
                    // استخراج بيانات الطالب من الـ UserControl
                    Student studentData = studentCtrl.StudentData; 
                    bool isPresent = studentCtrl.IsPresent; // حالة الطالب

                    string status = isPresent ? "Present" : "Absent";

                    // استدعاء الحضور

                    MessageBox.Show(lectureId.ToString());
                    MessageBox.Show(studentData.StudentId.ToString());
                    MessageBox.Show(status);
                    MessageBox.Show(studentCtrl.studnetNote);
                    bool result = doc.AttendStudent(lectureId, studentData.StudentId, status,studentCtrl.studnetNote);

                    if (!result)
                    {
                        // ممكن تعرض رسالة أو تتجاهل إذا الحضور مسجل مسبقًا
                        Console.WriteLine($"لم يتم تسجيل الطالب {studentData.StudentName} (ربما مسجل مسبقًا)");
                    }
                }
            }

            MessageBox.Show("تم تسجيل الحضور");

        }

        private void Btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

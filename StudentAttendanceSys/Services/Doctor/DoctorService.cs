using System;
using System.Linq;
using System.Collections.Generic;
using StudentAttendanceSys.Models;
using StudentAttendanceSys.DataAccess;
using System.Data.SqlClient;

namespace StudentAttendanceSys.Services
{
    internal class DoctorService
    {
        public List<doctorCourses> GetRelatiedCourses(int doctorId)
        {
            string query = @"
        SELECT 
            c.Course_ID,
            c.Course_Name,
            d.Department_Name
        FROM dbo.tbl_Course c
        INNER JOIN dbo.tbl_Course_Department cd ON c.Course_ID = cd.Course_ID
        INNER JOIN dbo.tbl_Department d ON cd.Department_ID = d.Department_ID 
        WHERE c.User_ID = "+doctorId+";";

            var dbManager = new DbConnectionManager();
            try
            {
               

                return dbManager.ExecuteReader(query, reader =>
                {
                    var courseMap = new Dictionary<int, doctorCourses>();

                    while (reader.Read())
                    {
                        int courseId = (int)reader["Course_ID"];
                        string courseName = (string)reader["Course_Name"];
                        string departmentName = (string)reader["Department_Name"];

                        if (!courseMap.ContainsKey(courseId))
                        {
                            courseMap[courseId] = new doctorCourses(courseId, courseName, new List<string>());
                        }

                        courseMap[courseId].Departments.Add(departmentName);
                    }

                    return courseMap.Values.ToList();
                });
            }
            catch (Exception ex)
            {
                // Log the exception appropriately
                return new List<doctorCourses>();
            }
            finally
            {
                dbManager.Close();
            }
        }
       
        public doctorCourseDetails GetCourseDetails(int courseId)
        {
            var courseDetails = new doctorCourseDetails
            {
                CourseID = courseId,
                Departments = new List<string>(),
                Lectures = new List<LectureInfo>()
            };

            var dbManager = new DbConnectionManager();

            try
            {
                string query = @"
    SELECT 
        c.Course_ID,
        c.Course_Name,
        c.Course_code,
        d.Department_Name,
        (
            SELECT COUNT(DISTINCT s.Student_ID)
            FROM tbl_Student s
            WHERE s.Department_ID = cd.Department_ID
        ) AS StudentCount,
        l.Lecture_ID,
        l.Lecture_number,
        l.Date
    FROM tbl_Course AS c
    LEFT JOIN tbl_Course_Department AS cd 
        ON c.Course_ID = cd.Course_ID
    LEFT JOIN tbl_Department AS d 
        ON cd.Department_ID = d.Department_ID
    LEFT JOIN tbl_lectures AS l 
        ON c.Course_ID = l.Course_ID
    WHERE c.Course_ID ="+courseId+"ORDER BY l.Lecture_number;";


                var departmentSet = new HashSet<string>();
                var lectureSet = new HashSet<int>();

                dbManager.ExecuteReader(query, reader =>
                {
                    while (reader.Read())
                    {
                        // Set once
                        if (string.IsNullOrEmpty(courseDetails.CourseName))
                        {
                            courseDetails.CourseName = reader["Course_Name"].ToString();
                            courseDetails.CourseCode = reader["Course_code"].ToString();
                            courseDetails.StudentCount = (int)reader["StudentCount"];
                        }

                        // Add unique departments
                        string departmentName = reader["Department_Name"]?.ToString();
                        if (!string.IsNullOrEmpty(departmentName))
                        {
                            departmentSet.Add(departmentName);
                        }

                        // Add unique lectures
                        if (reader["Lecture_ID"] != DBNull.Value)
                        {
                            int lectureId = (int)reader["Lecture_ID"];
                            if (!lectureSet.Contains(lectureId))
                            {
                                courseDetails.Lectures.Add(new LectureInfo
                                {
                                    LectureID = lectureId,
                                    LectureNumber = (int)reader["Lecture_number"],
                                    Date = (DateTime)reader["Date"]
                                });
                                lectureSet.Add(lectureId);
                            }
                        }
                    }

                    courseDetails.Departments = departmentSet.ToList();
                    return true;
                });

                return courseDetails;
            }
            catch (Exception ex)
            {
                // Log the exception
                return null;
            }
            finally
            {
                dbManager.Close();
            }
        }

        public List<Student> GetStudents(int courseId)
        {
            string query = @"
        SELECT DISTINCT 
            s.Student_ID,
            s.Student_Name,
            d.Department_ID,
            d.Department_Name
        FROM 
            tbl_Student AS s
        INNER JOIN 
            tbl_Department AS d
            ON s.Department_ID = d.Department_ID
        WHERE 
            d.Department_ID = (
                SELECT cd.Department_ID
                FROM tbl_Course_Department AS cd
                WHERE cd.Course_ID = @CourseID
            )
        ORDER BY s.Student_Name;
    ";

            var dbManager = new DbConnectionManager();
            try
            {
                return dbManager.ExecuteReader(query, reader =>
                {
                    var students = new List<Student>();

                    while (reader.Read())
                    {
                        students.Add(new Student(
                            (int)reader["Student_ID"],
                            (string)reader["Student_Name"],
                            (int)reader["Department_ID"],
                            (string)reader["Department_Name"]
                        ));
                    }

                    return students;
                },
                new SqlParameter("@CourseID", courseId)); // إضافة المعامل هنا
            }
            catch (Exception ex)
            {
                // سجل الخطأ
                return new List<Student>();
            }
            finally
            {
                dbManager.Close();
            }
        }


        public bool AttendStudent(int lectureId, int studentId, string status, string notes = null)
        {
            string checkQuery = @"
                SELECT Attendance_ID
                FROM tbl_Attendance
                WHERE Lecture_ID ="+lectureId+ " AND Student_ID =" + studentId + ";";

            string insertQuery = @"
                INSERT INTO tbl_Attendance (Lecture_ID, Student_ID, Status, Notes)
                VALUES (" + lectureId + ", " + studentId + "," + status + "," + notes + ")";

            var dbManager = new DbConnectionManager();
            try
            {
                bool alreadyExists = dbManager.ExecuteReader(checkQuery, reader =>
                {
                    return reader.Read(); // إذا وجد صف واحد على الأقل
                });

                if (alreadyExists)
                {
                    // الطالب مسجل مسبقًا
                    return false;
                }

                // تسجيل الحضور
                dbManager.ExecuteNonQuery(insertQuery);

                return true;
            }
            catch (Exception ex)
            {
                // سجل الخطأ
                return false;
            }
            finally
            {
                dbManager.Close();
            }
        }

    }
}

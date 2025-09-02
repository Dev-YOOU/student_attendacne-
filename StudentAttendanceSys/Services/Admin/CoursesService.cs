using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentAttendanceSys.DataAccess;
using StudentAttendanceSys.Models;
using System.Data.SqlClient;
using System.Data;

namespace StudentAttendanceSys.Services.Admin
{

    public class CoursesService
    {

        //هاذي الداله بسبب ان معرف الماده لا يزيد تلقائي اذا شفت ذي يايوسف عدل قاعدة البيانات او خليها بذي الطريقه
        public int getLastCourseId()
        {
            string query = @"SELECT ISNULL(MAX(Course_ID), 0) + 1 AS New_Course_ID
                     FROM tbl_Course;";

            DbConnectionManager dbManager = null;
            try
            {
                dbManager = new DbConnectionManager(); // إنشاء مثيل جديد للاتصال

                int newId = dbManager.ExecuteReader<int>(query, reader => {
                    if (reader.Read())
                    {
                        object resultObject = reader["New_Course_ID"];
                        if (resultObject != null && resultObject != DBNull.Value)
                        {
                            return Convert.ToInt32(resultObject);
                        }
                    }
                    return 1; // إذا لم يتم العثور على أي نتائج، أو الجدول فارغ
                });

                return newId;
            }
            catch (Exception ex)
            {
                return -1; // قيمة تدل على حدوث خطأ
            }
            finally
            {
                if (dbManager != null)
                {
                    dbManager.Close();
                }
            }
        }


        public int AddCourse(string CourseName, string CourseCode, int FacultyId)
        {
            int CourseId = getLastCourseId();
            string query = @"INSERT INTO tbl_Course
                            (Course_ID, Course_Name, Course_Code, User_ID)
                            VALUES (
                            @CourseId,
                            @CourseName,
                            @CourseCode,
                            @FacultyId);";

            DbConnectionManager dbManager = null;
            try
            {
                dbManager = new DbConnectionManager(); // إنشاء مثيل جديد للاتصال
                var param = new SqlParameter[]{
            new SqlParameter("@CourseId", SqlDbType.Int) { Value = CourseId },
            new SqlParameter("@CourseName", SqlDbType.NVarChar) { Value = CourseName },
            new SqlParameter("@CourseCode", SqlDbType.NVarChar) { Value = CourseCode },
            new SqlParameter("@FacultyId", SqlDbType.Int) { Value = FacultyId }
            };

                dbManager.ExecuteNonQuery(query, param);
                return CourseId;
            }
            catch (Exception ex)
            {
                return -1;
            }
            finally
            {
                if (dbManager != null)
                {
                    dbManager.Close();
                }
            }
        }


        public bool UpdateCourse(int courseId, string newCourseName, string newCourseCode, int newFacultyId)
        {
            string query = @"UPDATE tbl_Course
                            SET
                                Course_Name = @newCourseName,
                                Course_Code = @newCourseCode,
                                User_ID = @newFacultyId
                            WHERE
                                Course_ID = @courseId;";

            DbConnectionManager dbManager = null;
            try
            {
                dbManager = new DbConnectionManager(); // إنشاء مثيل جديد للاتصال
                var param = new SqlParameter[]{
                new SqlParameter("@courseId", SqlDbType.Int) { Value = courseId },
                new SqlParameter("@newCourseName", SqlDbType.NVarChar) { Value = newCourseName },
                new SqlParameter("@newCourseCode", SqlDbType.NVarChar) { Value = newCourseCode },
                new SqlParameter("@newFacultyId", SqlDbType.Int) { Value = newFacultyId }
                };

                dbManager.ExecuteNonQuery(query, param);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                if (dbManager != null)
                {
                    dbManager.Close();
                }
            }
        }


        public bool DeleteCourse(int courseId)
        {
            string query = @"
            -- حذف الحضور المرتبط بالمادة حتى إن لم توجد محاضرات
            DELETE FROM [dbo].[tbl_Attendance]
            WHERE Lecture_ID IN (
                SELECT Lecture_ID FROM [dbo].[tbl_lectures] WHERE Course_ID = @Course_ID
            );

            -- حذف العلاقات مع الأقسام
            DELETE FROM [dbo].[tbl_Course_Department] WHERE Course_ID = @Course_ID;

            -- حذف علاقات الطلاب
            DELETE FROM [dbo].[tbl_Student_Course] WHERE Course_ID = @Course_ID;

            -- حذف المحاضرات (إن وجدت)
            DELETE FROM [dbo].[tbl_lectures] WHERE Course_ID = @Course_ID;

            -- حذف المادة نفسها
            DELETE FROM [dbo].[tbl_Course] WHERE Course_ID = @Course_ID;
            ";

            DbConnectionManager dbManager = null;

            try
            {
                dbManager = new DbConnectionManager();
                var param = new SqlParameter("@Course_ID", SqlDbType.Int) { Value = courseId };

                dbManager.ExecuteNonQuery(query, param);
                dbManager.Close();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                if (dbManager != null)
                {
                    dbManager.Close();
                }
            }
        }


        public List<Course> getCoursesByDepartmentId(int departmentId)
        {
            string query = @"
                        SELECT 
                            c.Course_ID, 
                            c.Course_Name, 
                            c.Course_code, 
                            c.User_ID, 
                            u.User_Full_Name, 
                            d.Department_Name, 
                            cd.Department_ID 
                        FROM dbo.tbl_Course c 
                        INNER JOIN dbo.tbl_Course_Department cd ON c.Course_ID = cd.Course_ID 
                        INNER JOIN dbo.tbl_Department d ON cd.Department_ID = d.Department_ID
                        LEFT JOIN dbo.tbl_Users u ON c.User_ID = u.User_ID
                        WHERE cd.Department_ID = @Department_ID;
                    ";

            List<Course> courses = new List<Course>();
            DbConnectionManager dbManager = null; // سيتم تهيئته داخل try block
            try
            {
                dbManager = new DbConnectionManager(); // إنشاء مثيل جديد للاتصال
                var param = new SqlParameter("@Department_ID", SqlDbType.Int) { Value = departmentId };

                courses = dbManager.ExecuteReader(query, reader =>
                {
                    List<Course> list = new List<Course>();
                    while (reader.Read())
                    {
                        list.Add(new Course(
                            (int)reader["Course_ID"],
                            (string)reader["Course_Name"],
                            (string)reader["Course_code"],
                            (int)reader["User_ID"],
                            (string)reader["User_Full_Name"],
                            (int)reader["Department_ID"],
                            (string)reader["Department_Name"]));
                    }
                    return list;
                }, param);

                return courses;
            }
            catch (Exception ex)
            {
                return new List<Course>();
            }
            finally
            {
                if (dbManager != null)
                {
                    dbManager.Close();
                }
            }
        }



        public Course getCourseById(int courseID)
        {
            string query = @"
                        SELECT 
                            c.Course_ID, 
                            c.Course_Name, 
                            c.Course_code, 
                            c.User_ID, 
                            u.User_Full_Name,
                            d.Department_Name, 
                            cd.Department_ID 
                        FROM dbo.tbl_Course c 
                        INNER JOIN dbo.tbl_Course_Department cd ON c.Course_ID = cd.Course_ID 
                        INNER JOIN dbo.tbl_Department d ON cd.Department_ID = d.Department_ID
                        LEFT JOIN dbo.tbl_Users u ON c.User_ID = u.User_ID
                        WHERE c.Course_ID = @Course_ID;
                        "; 
            Course result = new Course(0, null, null, 0, null, 0, null);
            DbConnectionManager dbManager = null; // سيتم تهيئته داخل try block
            try
            {
                dbManager = new DbConnectionManager(); // إنشاء مثيل جديد للاتصال
                var param = new SqlParameter("@Course_ID", SqlDbType.Int) { Value = courseID };

                result = dbManager.ExecuteReader(query, reader =>
                {
                    if (reader.Read())
                    {
                        return new Course(
                             (int)reader["Course_ID"],
                             (string)reader["Course_Name"],
                             (string)reader["Course_code"],
                             (int)reader["User_ID"],
                             (string)reader["User_Full_Name"],
                             (int)reader["Department_ID"],
                             (string)reader["Department_Name"]);
                    }
                    return result;
                }, param);

                return result;
            }
            catch (Exception ex)
            {
                return result;
            }
            finally
            {
                if (dbManager != null)
                {
                    dbManager.Close();
                }
            }
        }

        
        public List<Course> getAllCourses()
        {
            string query = @"
        SELECT 
            c.Course_ID, 
            c.Course_Name, 
            c.Course_code, 
            c.User_ID, 
            u.User_Full_Name, 
            d.Department_Name, 
            cd.Department_ID 
        FROM dbo.tbl_Course c
        INNER JOIN dbo.tbl_Course_Department cd ON c.Course_ID = cd.Course_ID
        INNER JOIN dbo.tbl_Department d ON cd.Department_ID = d.Department_ID
        INNER JOIN dbo.tbl_Users u ON c.User_ID = u.User_ID;
    ";

            DbConnectionManager dbManager = null;
            try
            {
                dbManager = new DbConnectionManager();
                return dbManager.ExecuteReader(query, reader =>
                {
                    List<Course> list = new List<Course>();
                    while (reader.Read())
                    {
                        list.Add(new Course(
                            (int)reader["Course_ID"],
                            (string)reader["Course_Name"],
                            (string)reader["Course_code"],
                            (int)reader["User_ID"],
                            (string)reader["User_Full_Name"],     // إضافة اسم الدكتور هنا
                            (int)reader["Department_ID"],
                            (string)reader["Department_Name"]
                        ));
                    }
                    return list;
                });
            }
            catch (Exception ex)
            {
                // يُفضل تسجيل الخطأ هنا
                return new List<Course>();
            }
            finally
            {
                dbManager?.Close();
            }
        }



        /*
        public List<Course> ShowCourses()
        {
            string query = @"
                        SELECT 
                            Course_ID, 
                            Course_Name 
                        FROM dbo.tbl_Course;
                    ";

            DbConnectionManager dbManager = null;
            try
            {
                dbManager = new DbConnectionManager();
                return dbManager.ExecuteReader(query, reader =>
                {
                    List<Course> list = new List<Course>();
                    while (reader.Read())
                    {
                        list.Add(new Course(
                            (int)reader["Course_ID"],
                            (string)reader["Course_Name"]
                        ));
                    }
                    return list;
                });
            }
            catch (Exception ex)
            {
                // يُفضل تسجيل الخطأ هنا
                return new List<Course>();
            }
            finally
            {
                dbManager?.Close();
            }
        }
        */

    }
}


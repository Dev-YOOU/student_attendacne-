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
    public class StudentService 
    {


        public List<Student> getAllStudents()
        {
            string query = "SELECT s.Student_ID," +
                "s.Student_Name," +
                "s.Department_ID," +
                "d.Department_Name " +
                "FROM dbo.tbl_Student s " +
                "INNER JOIN dbo.tbl_Department d ON s.Department_ID = d.Department_ID;";

            List<Student> result = new List<Student>();
            DbConnectionManager dbManager = null; // سيتم تهيئته داخل try block
            try
            {
                dbManager = new DbConnectionManager(); // إنشاء مثيل جديد للاتصال
                return dbManager.ExecuteReader(query, reader =>
                {
                    List<Student> list = new List<Student>();
                    while (reader.Read())
                    {
                        list.Add(new Student(
                            (int)reader["Student_ID"],
                            (string)reader["Student_Name"],
                            (int)reader["Department_ID"],
                            (string)reader["Department_Name"]));
                    }
                    return list;
                });
            }
            catch (Exception ex)
            {
                // Log the exception
                return new List<Student>();
            }
            finally
            {
                if (dbManager != null)
                {
                    dbManager.Close();
                }
            }
        }


        public bool addStudent(string StudentName, int StudentId, int DepartmentId)
        {
            string query = "INSERT INTO dbo.tbl_Student " +
                           "(Student_ID, Student_Name, Department_ID) " +
                           "VALUES (@StudentID, @StudentName, @DepartmentID);";

            DbConnectionManager dbManager = null;
            try
            {
                dbManager = new DbConnectionManager();

                var param = new SqlParameter[]
                {
            new SqlParameter("@StudentID", SqlDbType.Int) { Value = StudentId },
            new SqlParameter("@StudentName", SqlDbType.NVarChar, 100) { Value = StudentName },
            new SqlParameter("@DepartmentID", SqlDbType.Int) { Value = DepartmentId }
                };

                dbManager.ExecuteNonQuery(query, param);
                return true;
            }
            catch (Exception ex)
            {
                // سجل الخطأ إذا أردت
                return false;
            }
            finally
            {
                if (dbManager != null)
                    dbManager.Close();
            }
        }

        
        public bool UpdateStudent(string newStudentName, int newStudentId, int newDepartmentID, int oldStudentId)
        {
            string query = @"UPDATE tbl_Student
                    SET
                        Student_Name = @newStudentName,
                        Student_ID = @newStudentId,
                        Department_ID = @newDepartmentID
                    WHERE
                        Student_ID = @oldStudentId;";

            DbConnectionManager dbManager = null;
            try
            {
                dbManager = new DbConnectionManager(); // إنشاء مثيل جديد للاتصال
                var param = new SqlParameter[]{
                new SqlParameter("@newStudentName", SqlDbType.NVarChar) { Value = newStudentName },
                new SqlParameter("@newStudentId", SqlDbType.Int) { Value = newStudentId },
                new SqlParameter("@newDepartmentID", SqlDbType.Int) { Value = newDepartmentID },
                new SqlParameter("@oldStudentId", SqlDbType.Int) { Value = oldStudentId }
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


        public bool DeleteStudent(int studentId)
        {
            string query = @"
            -- حذف المحاضرات (إن وجدت)
            DELETE FROM [dbo].[tbl_Attendance] WHERE Student_ID = @Student_ID;

            -- حذف العلاقات مع المواد
            DELETE FROM [dbo].[tbl_Student_Course] WHERE Student_ID = @Student_ID;

            -- حذف الطالب نفسه
            DELETE FROM [dbo].[tbl_Student] WHERE Student_ID = @Student_ID;
            ";

            DbConnectionManager dbManager = null;

            try
            {
                dbManager = new DbConnectionManager();
                var param = new SqlParameter("@Student_ID", SqlDbType.Int) { Value = studentId };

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


    }
}

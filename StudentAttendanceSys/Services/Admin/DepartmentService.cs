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
    /// <summary>
    /// خدمة لإدارة الأقسام (Department) - إضافة أقسام إلى قاعدة البيانات.
    /// </summary>
    public class DepartmentService
    {
        // مدير الاتصال بقاعدة البيانات

        /// <summary>
        /// مُنشئ الخدمة يقوم بتهيئة الاتصال بقاعدة البيانات.
        /// </summary>

        /// <summary>
        /// إضافة قسم جديد إلى قاعدة البيانات باستخدام الإجراء المخزن Add_Department.
        /// </summary>
        /// <param name="departmentId">رقم القسم</param>
        /// <param name="departmentName">اسم القسم</param>
        /// <returns>ترجع true إذا نجحت الإضافة، و false إذا فشلت</returns>
        
        
        /*
        public bool AddDepartment(int departmentId, string departmentName)
        {
            try
            {
                // إنشاء أمر SQL لتشغيل الإجراء المخزن
                using (SqlCommand cmd = new SqlCommand("Add_Department", _db.GetConnection()))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // إضافة المعاملات (parameters) إلى الأمر
                    cmd.Parameters.AddWithValue("@Department_ID", departmentId);
                    cmd.Parameters.AddWithValue("@Department_Name", departmentName);

                    // فتح الاتصال وتنفيذ الأمر
                    _db.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    _db.Close();

                    // التحقق من نجاح العملية
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                // طباعة الخطأ في حالة الفشل
                Console.WriteLine("خطأ أثناء إضافة القسم: " + ex.Message);

                // تأكد من إغلاق الاتصال
                _db.Close();
                return false;
            }
        }
        */
        public List<Department> getAllDepartment()
        {
            string query = "SELECT * FROM dbo.tbl_Department WHERE Department_ID <> 0;";
            List<Department> result = new List<Department>();
            DbConnectionManager dbManager = null; // سيتم تهيئته داخل try block
            try
            {
                dbManager = new DbConnectionManager(); // إنشاء مثيل جديد للاتصال
                return dbManager.ExecuteReader(query, reader =>
                {
                    List<Department> list = new List<Department>();
                    while (reader.Read())
                    {
                        list.Add(new Department(
                            (int)reader["Department_ID"],
                            (string)reader["Department_Name"]));
                    }
                    return list;
                });
            }
            catch (Exception ex)
            {

                return new List<Department>();
            }
            finally
            {
                if (dbManager != null)
                {
                    dbManager.Close();
                }
            }
        }

        public List<Department> getAllDepartmentsByCourseId(int CourseId)
        {
            string query = "SELECT d.Department_ID, d.Department_Name FROM tbl_Course_Department" +
                           " cd INNER JOIN tbl_Department d ON cd.Department_ID = d.Department_ID" +
                           " WHERE cd.Course_ID = @CourseId;";
            List<Department> result = new List<Department>();
            DbConnectionManager dbManager = null; // سيتم تهيئته داخل try block
            try
            {
                dbManager = new DbConnectionManager(); // إنشاء مثيل جديد للاتصال
                var param = new SqlParameter("@CourseId", SqlDbType.Int) { Value = CourseId };
                return dbManager.ExecuteReader(query, reader =>
                {
                    List<Department> list = new List<Department>();
                    while (reader.Read())
                    {
                        list.Add(new Department(
                            (int)reader["Department_ID"],
                            (string)reader["Department_Name"]));
                    }
                    return list;
                }, param);
            }
            catch (Exception ex)
            {

                return new List<Department>();
            }
            finally
            {
                if (dbManager != null)
                {
                    dbManager.Close();
                }
            }
        }

        public bool AddCourseDepartments(int courseId, List<int> departmentIds)
        {
            DbConnectionManager dbManager = null;

            try
            {
                dbManager = new DbConnectionManager();

                //إدخال الربط الجديد
                string insertQuery = "INSERT INTO tbl_Course_Department (Course_ID, Department_ID) VALUES (@courseId, @deptId)";

                foreach (int deptId in departmentIds)
                {
                    var insertParam = new SqlParameter[]
                    {
                        new SqlParameter("@courseId", SqlDbType.Int) { Value = courseId },
                        new SqlParameter("@deptId", SqlDbType.Int) { Value = deptId }
                    };
                    dbManager.ExecuteNonQuery(insertQuery, insertParam);
                }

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


        /*
        public bool AddUserDepartment(int userId, int departmentId)
        {
            DbConnectionManager dbManager = null;

            try
            {
                dbManager = new DbConnectionManager();

                string insertQuery = "INSERT INTO tbl_Faculty_department (User_ID, Department_ID) VALUES (@userId, @departmentId)";

                var parameters = new SqlParameter[]
                {
            new SqlParameter("@userId", SqlDbType.Int) { Value = userId },
            new SqlParameter("@departmentId", SqlDbType.Int) { Value = departmentId }
                };

                dbManager.ExecuteNonQuery(insertQuery, parameters);

                return true;
            }
            catch (Exception ex)
            {
                // يمكن تسجيل الخطأ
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
        */

        public bool UpdateCourseDepartments(int courseId, List<int> departmentIds)
        {
            DbConnectionManager dbManager = null;

            try
            {
                dbManager = new DbConnectionManager();
                dbManager.Open();

                // 1. حذف الربط القديم
                string deleteQuery = "DELETE FROM tbl_Course_Department WHERE Course_ID = @courseId";
                var deleteParam = new SqlParameter[]
                {
                    new SqlParameter("@courseId", SqlDbType.Int) { Value = courseId }
                };
                dbManager.ExecuteNonQuery(deleteQuery, deleteParam);

                // 2. إدخال الربط الجديد
                string insertQuery = "INSERT INTO tbl_Course_Department (Course_ID, Department_ID) VALUES (@courseId, @deptId)";

                foreach (int deptId in departmentIds)
                {
                    var insertParam = new SqlParameter[]
                    {
                        new SqlParameter("@courseId", SqlDbType.Int) { Value = courseId },
                        new SqlParameter("@deptId", SqlDbType.Int) { Value = deptId }
                    };
                    dbManager.ExecuteNonQuery(insertQuery, insertParam);
                }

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


        public bool editUserDepartment(int userId, int departmentId)
        {
            DbConnectionManager dbManager = null;

            try
            {
                dbManager = new DbConnectionManager();
                dbManager.Open();

                // 1. حذف الربط القديم للمستخدم
                string deleteQuery = "DELETE FROM tbl_Faculty_department WHERE User_ID = @userId";
                var deleteParam = new SqlParameter[]
                {
            new SqlParameter("@userId", SqlDbType.Int) { Value = userId }
                };
                dbManager.ExecuteNonQuery(deleteQuery, deleteParam);

                // 2. إضافة الربط الجديد
                string insertQuery = "INSERT INTO tbl_Faculty_department (User_ID, Department_ID) VALUES (@userId, @deptId)";
                var insertParam = new SqlParameter[]
                {
            new SqlParameter("@userId", SqlDbType.Int) { Value = userId },
            new SqlParameter("@deptId", SqlDbType.Int) { Value = departmentId }
                };
                dbManager.ExecuteNonQuery(insertQuery, insertParam);

                return true;
            }
            catch (Exception ex)
            {
                // يمكنك تسجيل الخطأ هنا إذا لزم الأمر
                return false;
            }
            finally
            {
                if (dbManager != null)
                    dbManager.Close();
            }
        }



        public bool addDepartment(string DepartmentName)
        {
            string query = "INSERT INTO tbl_Department " +
                           "(Department_ID, Department_Name) " +
                           "SELECT ISNULL(MAX(Department_ID), 0) +1," +
                           "@DepartmentName FROM tbl_Department; ";
            //القسم يزيد تلقائي ID كان يجب جعل

            DbConnectionManager dbManager = null;
            try
            {
                dbManager = new DbConnectionManager();

                var param = new SqlParameter[]
                {
                    new SqlParameter("@DepartmentName", SqlDbType.NVarChar) { Value = DepartmentName },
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

        public bool editDepartment(int DepartmentId, string DepartmentName)
        {
            string query = @"
                        UPDATE tbl_Department
                        SET Department_Name = @DepartmentName
                        WHERE Department_ID = @DepartmentId;";

            DbConnectionManager dbManager = null;
            try
            {
                dbManager = new DbConnectionManager();

                var param = new SqlParameter[]
                {
                    new SqlParameter("@DepartmentName", SqlDbType.NVarChar) { Value = DepartmentName },
                    new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = DepartmentId }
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

        public bool DeleteDepartment(int DepartmentId)
        {
                string query = @"

                        -- تحديث بيانات الطلاب لربطهم بالقسم الوهمي
                        UPDATE [dbo].[tbl_Student]
                        SET Department_ID = 0
                        WHERE Department_ID = @DepartmentId;

                        -- تحديث ربط المقررات بالأقسام
                        UPDATE [dbo].[tbl_Course_Department]
                        SET Department_ID = 0
                        WHERE Department_ID = @DepartmentId;

                        -- تحديث ربط أعضاء هيئة التدريس بالأقسام
                        UPDATE [dbo].[tbl_Faculty_department]
                        SET Department_ID = 0
                        WHERE Department_ID = @DepartmentId;

                        -- حذف القسم نفسه
                        DELETE FROM [dbo].[tbl_Department]
                        WHERE Department_ID = @DepartmentId;
                        ";

                DbConnectionManager dbManager = null;

                try
                {
                    dbManager = new DbConnectionManager();
                    var param = new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = DepartmentId };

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

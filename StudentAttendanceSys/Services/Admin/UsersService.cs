using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentAttendanceSys.DataAccess;
using StudentAttendanceSys.Models;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace StudentAttendanceSys.Services.Admin
{
    internal class UsersService
    {

        public int getLastDoctorId()
        {
            string query = @"SELECT ISNULL(MAX(User_ID), 100) + 1 AS New_Doctor_ID
                     FROM tbl_Users
                     WHERE User_Type = 'Doctor';";

            DbConnectionManager dbManager = null;
            try
            {
                dbManager = new DbConnectionManager();

                int newId = dbManager.ExecuteReader<int>(query, reader => {
                    if (reader.Read())
                    {
                        object resultObject = reader["New_Doctor_ID"];
                        if (resultObject != null && resultObject != DBNull.Value)
                        {
                            return Convert.ToInt32(resultObject);
                        }
                    }
                    return 101; // بداية الأرقام الخاصة بالدكاترة
                });

                return newId;
            }
            catch (Exception ex)
            {
                // من الأفضل تسجيل الخطأ للمتابعة
                return -1; // في حالة الخطأ
            }
            finally
            {
                if (dbManager != null)
                {
                    dbManager.Close();
                }
            }
        }

        public string getUserPassword(int userId)
        {
            string query = "SELECT User_Password FROM tbl_Users WHERE User_ID = @userId";

            DbConnectionManager dbManager = null;
            try
            {
                dbManager = new DbConnectionManager();

                return dbManager.ExecuteReader<string>(query, reader => {
                    if (reader.Read())
                    {
                        object resultObject = reader["User_Password"];
                        if (resultObject != null && resultObject != DBNull.Value)
                        {
                            return resultObject.ToString();
                        }
                    }
                    return null; // في حال لم يتم العثور على المستخدم
                },
                new SqlParameter[] {
            new SqlParameter("@userId", SqlDbType.Int) { Value = userId }
                });
            }
            catch (Exception ex)
            {
                // سجل الخطأ إن رغبت
                return null;
            }
            finally
            {
                if (dbManager != null)
                    dbManager.Close();
            }
        }
  
        public List<Users> getAllDoctors()
        {
            string query = @"
                            SELECT User_ID, User_Name, User_Full_Name, User_Telphone, User_Email
                            FROM tbl_Users 
                            WHERE User_Type = 'Doctor';
                            ";

            DbConnectionManager dbManager = null; // سيتم تهيئته داخل try block
            List<Users> result = new List<Users>();

            try
            {
                dbManager = new DbConnectionManager(); // إنشاء مثيل جديد للاتصال
                return dbManager.ExecuteReader(query, reader =>
                {
                    List<Users> list = new List<Users>();
                    while (reader.Read())
                    {
                        list.Add(new Users(
                            (int)reader["User_ID"],
                            (string)reader["User_Name"],
                            (string)reader["User_Full_Name"],
                            (string)reader["User_Telphone"],
                            (string)reader["User_Email"]
                            ));
                    }
                    return list;
                });
            }
            catch (Exception ex)
            {
                // Log the exception
                return new List<Users>();
            }
            finally
            {
                if (dbManager != null)
                {
                    dbManager.Close();
                }
            }
        }
       
        public bool addDoctor(string userType, string userName, string fullName, string password, string phoneNumber, string email)
        {
            string query = "INSERT INTO dbo.tbl_Users " +
                               "(User_ID, User_Type, User_Name, User_Password, User_Full_Name, User_Telphone, User_Email) " +
                               "VALUES (@UserID, @UserType, @UserName, @UserPassword, @UserFullName, @UserTelphone, @UserEmail);";

            DbConnectionManager dbManager = null;
            try
            {
                dbManager = new DbConnectionManager();

                int newUserId = getLastDoctorId();
                var param = new SqlParameter[]
                        {
            new SqlParameter("@UserID", SqlDbType.Int) { Value = newUserId },
            new SqlParameter("@UserType", SqlDbType.NVarChar, 50) { Value = userType },
            new SqlParameter("@UserName", SqlDbType.NVarChar, 100) { Value = userName },
            new SqlParameter("@UserPassword", SqlDbType.NVarChar, 100) { Value = password },
            new SqlParameter("@UserFullName", SqlDbType.NVarChar, 100) { Value = fullName },
            new SqlParameter("@UserTelphone", SqlDbType.NVarChar, 15) { Value = phoneNumber },
            new SqlParameter("@UserEmail", SqlDbType.NVarChar, 100) { Value = email }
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

        public bool editDoctor(int userId, string userName, string fullName, string phoneNumber, string email)
        {
            string query = @"
                            UPDATE dbo.tbl_Users
                            SET 
                                User_Name = @UserName,
                                User_Full_Name = @UserFullName,
                                User_Telphone = @UserTelphone,
                                User_Email = @UserEmail
                            WHERE User_ID = @UserID AND User_Type = 'Doctor';";

            DbConnectionManager dbManager = null;

            try
            {
                dbManager = new DbConnectionManager();

                var param = new SqlParameter[]
                {
            new SqlParameter("@UserID", SqlDbType.Int) { Value = userId },
            new SqlParameter("@UserName", SqlDbType.NVarChar, 100) { Value = userName },
            new SqlParameter("@UserFullName", SqlDbType.NVarChar, 100) { Value = fullName },
            new SqlParameter("@UserTelphone", SqlDbType.NVarChar, 15) { Value = phoneNumber },
            new SqlParameter("@UserEmail", SqlDbType.NVarChar, 100) { Value = email }
                };

                // لا تقم بإسناد الناتج لأي متغير لأن الدالة void
                dbManager.ExecuteNonQuery(query, param);

                // نُرجع userId بافتراض نجاح العملية، لأننا لا نملك عدد الصفوف المتأثرة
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

        public bool DeleteDoctor(int userId)
        {
            string query = @"

            -- تحديث المقررات المرتبطة بالدكتور ليصبح المحاضر غير محدد
            UPDATE[dbo].[tbl_Course]
            SET User_ID = 0
            WHERE User_ID = @User_ID;

            -- حذف العلاقات مع الأقسام
            DELETE FROM [dbo].[tbl_Faculty_department] WHERE User_ID = @User_ID;

            -- حذف الدكتور من جدول المستخدمين
            DELETE FROM [dbo].[tbl_Users] WHERE User_ID = @User_ID;
            ";

            DbConnectionManager dbManager = null;

            try
            {
                dbManager = new DbConnectionManager();
                var param = new SqlParameter("@User_ID", SqlDbType.Int) { Value = userId };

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











        /*
        public List<Users> getAllDoctorsAndDepartmint()
        {
            string query = "SELECT u.User_Name, u.User_ID, u.User_Full_Name, u.User_Telphone, u.User_Email, d.Department_Name, d.Department_ID" +
                           " FROM tbl_Users u JOIN tbl_Faculty_department fd ON u.User_ID = fd.User_ID JOIN tbl_Department d ON fd.Department_ID = d.Department_ID" +
                           " WHERE u.User_Type = 'Doctor'; ";
            DbConnectionManager dbManager = null; // سيتم تهيئته داخل try block
            List<Users> result = new List<Users>();

            try
            {
                dbManager = new DbConnectionManager(); // إنشاء مثيل جديد للاتصال
                return dbManager.ExecuteReader(query, reader =>
                {
                    List<Users> list = new List<Users>();
                    while (reader.Read())
                    {
                        list.Add(new Users(
                        (string)reader["User_Name"],
                        (int)reader["User_ID"],
                        (string)reader["User_Full_Name"],
                        (string)reader["User_Telphone"],
                        (string)reader["User_Email"],
                        (string)reader["Department_Name"],
                        (int)reader["Department_ID"]));
                    }
                    return list;
                });
            }
            catch (Exception ex)
            {
                // Log the exception
                return new List<Users>();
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




        /*
        public List<Users> getAllDoctors()
        {
            string query = "SELECT User_ID, User_Type, User_Full_Name, User_Name, User_Telphone, User_Email " +
                "FROM tbl_Users WHERE User_Type = 'Doctor';";
            DbConnectionManager dbManager = null; // سيتم تهيئته داخل try block
            List<Users> result = new List<Users>();

            try
            {
                dbManager = new DbConnectionManager(); // إنشاء مثيل جديد للاتصال
                return dbManager.ExecuteReader(query, reader =>
                {
                    List<Users> list = new List<Users>();
                    while (reader.Read())
                    {
                        list.Add(new Users(
                            (int)reader["User_ID"],
                            (string)reader["User_Type"],
                            (string)reader["User_Full_Name"],
                            (string)reader["User_Name"],
                            (string)reader["User_Telphone"],
                            (string)reader["User_Email"]));
                    }
                    return list;
                });
            }
            catch (Exception ex)
            {
                // Log the exception
                return new List<Users>();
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


    }
}

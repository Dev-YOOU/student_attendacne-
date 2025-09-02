using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentAttendanceSys.Models
{
    //هاذا الكلاس كان يجب فصله الى كلاسات حسب الاستخدام
    public class Users
    {
        public int UserId { get; }
        public string UserType { get; }
        public string UserName { get; }
        public string UserFullName { get; }
        public string UserTelphone { get; }
        public string UserEmail { get; }

        public Users(int usersId, string usersType, string usersName, string usersFullName, string usersTelphone, string usersEmail)
        {
            UserId = usersId;
            UserType = usersType;
            UserName = usersName;
            UserFullName = usersFullName;
            UserTelphone = usersTelphone;
            UserEmail = usersEmail;
        }

        public Users(int usersId, string usersFullName)
        {
            UserId = usersId;
            UserFullName = usersFullName;
        }

        public Users(int usersId, string usersName, string usersFullName, string usersTelphone, string usersEmail)
        {
            UserId = usersId;
            UserName = usersName;
            UserFullName = usersFullName;
            UserTelphone = usersTelphone;
            UserEmail = usersEmail;
        }

    }
}


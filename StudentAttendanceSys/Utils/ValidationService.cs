using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentAttendanceSys.Utils
{
    public static class ValidationService
    {
        public static bool CheckIsEmpty(params string[] values)
        {
            foreach (var str in values)
            {
                if (string.IsNullOrWhiteSpace(str))
                {
                    return false;
                }
            }
            return true;
        }

        public static void AllowOnlyDigits(KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
//sql كلاس فيه دالة للتحقق هل النص فارغ او لا يجب اضافة بعض اساليب الامان للحمايه من ثغرة حقk
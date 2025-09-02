using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentAttendanceSys.Utils
{
    public static class ApplyStyle
    {
        public static void DataGridViewStyle(DataGridView dgv)
        {
            dgv.RightToLeft = RightToLeft.Yes;
            dgv.ClearSelection();
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; 
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.MultiSelect = false;
            dgv.AllowUserToResizeColumns = false;
            dgv.AllowUserToResizeRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false; 
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToOrderColumns = true;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.RowHeadersWidth = 51;
            dgv.RowTemplate.Height = 24;
            dgv.ReadOnly = true;


            // تلوين الصفوف المتناوبة
            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(224, 224, 224)
            };

            // تنسيق رأس الأعمدة
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Regular),
                SelectionBackColor = SystemColors.Highlight,
                SelectionForeColor = SystemColors.HighlightText,
                WrapMode = DataGridViewTriState.True
            };

        }


        public static void DataGridViewNamed(DataGridView dgv)
        {
            if (dgv.Columns.Count == 0) return;

            // قاموس من اسم الخاصية إلى التسمية العربية
            var columnNames = new Dictionary<string, string>()
            {
                { "CourseId", "معرّف المادة" },
                { "CourseName", "اسم المادة" },
                { "CourseCode", "كود المادة" },
                { "DoctorId", "رقم الدكتور" },
                { "DoctorName", "اسم الدكتور" },
                { "DepartmentId", "رقم القسم" },
                { "DepartmentName", "اسم القسم" },
                { "StudentId", "معرف الطالب" },
                { "StudentName", "اسم الطالب" },
                { "UserId", "معرف المستخدم" },
                { "UserType", "نوع المستخدم" },
                { "UserName", "اسم المستخدم" },
                { "UserFullName", "أسم الدكتور" },
                { "UserTelphone", "رقم الهاتف" },
                { "UserEmail", "البريد الإلكتروني" }
            };

            // إعادة التسمية فقط للأعمدة الموجودة
            foreach (var pair in columnNames)
               {
                 if (dgv.Columns.Contains(pair.Key))
                 {
                    dgv.Columns[pair.Key].HeaderText = pair.Value;
                 }
               }

            dgv.AllowUserToAddRows = false;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
               col.ReadOnly = true;
            }
        }

    }
}

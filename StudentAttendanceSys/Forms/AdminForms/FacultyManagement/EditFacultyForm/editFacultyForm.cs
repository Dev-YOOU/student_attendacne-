using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentAttendanceSys.Utils;
using StudentAttendanceSys.Services.Admin;
using StudentAttendanceSys.Models;
namespace StudentAttendanceSys.Forms.AdminForms.FacultyManagement.EditFacultyForm
{
    public partial class editFacultyForm : Form
    {
        UsersService usersService = new UsersService();

        int currentUserId;
        public editFacultyForm(int UserId, string UserName, string UserFullName, string UserTelphone, string UserEmail)
        {
            InitializeComponent();

            inputedUserName.Text = UserName;
            inputedFullName.Text = UserFullName;
            inputedPhoneNumber.Text = UserTelphone;
            inputedEmail.Text = UserEmail;
            currentUserId = UserId;

        }

        private void editFasultyBtn_Click(object sender, EventArgs e)
        {
            if (ValidationService.CheckIsEmpty(inputedFullName.Text, inputedUserName.Text, inputedPhoneNumber.Text, inputedEmail.Text))
            {
                
                bool editFacultySuccessId = usersService.editDoctor(currentUserId, inputedUserName.Text.ToString(),inputedFullName.Text.ToString(), inputedPhoneNumber.Text.ToString(), inputedEmail.Text.ToString());
                if (editFacultySuccessId)
                {
                    MessageBox.Show("تم تعديل الدكتور بنجاح",
                    "إعلام",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                    );
                    this.Close();
                    
                }
                else
                {
                    MessageBox.Show("حدثت مشكله في تعديل الدكتور",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                    );
                }
                
            }
            else
            {
                MessageBox.Show("يجب ملئ جميع الحقول", "Erorr", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void basswordAndPhoneNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidationService.AllowOnlyDigits(e);
        }
    }
}

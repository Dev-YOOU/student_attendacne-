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

namespace StudentAttendanceSys.Forms.AdminForms.FacultyManagement.AddFacultyForm
{
    public partial class addFacultyForm : Form
    {
        UsersService usersService = new UsersService();

        public addFacultyForm()
        {
            InitializeComponent();
        }

        private void addFasultyBtn_Click(object sender, EventArgs e)
        {
            if (ValidationService.CheckIsEmpty(inputedFullName.Text,inputedUserName.Text,inputedPassword.Text,inputedPhoneNumber.Text,inputedEmail.Text))
            {
                string userType = "Doctor";

                bool addFacultySuccessId = usersService.addDoctor(userType, inputedUserName.Text.ToString(), inputedFullName.Text.ToString(), inputedPassword.Text.ToString(), inputedPhoneNumber.Text.ToString(), inputedEmail.Text.ToString());
                if (addFacultySuccessId)
                {
                    MessageBox.Show("تم إضافة الدكتور بنجاح",
                    "إعلام",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                    );
                    this.Close();
                }
                else
                {
                    MessageBox.Show("حدثت مشكله في اضافة الدكتور",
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

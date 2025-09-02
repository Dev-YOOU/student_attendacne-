using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentAttendanceSys.Forms.AdminForms.DepartmentManagement.AddDepartmentForm;
using StudentAttendanceSys.Forms.AdminForms.DepartmentManagement.EditDepartmentForm;
using StudentAttendanceSys.Models;
using StudentAttendanceSys.Services.Admin;
using StudentAttendanceSys.Utils;

namespace StudentAttendanceSys.Forms.AdminForms.DepartmentManagement.UCDepartmentManagement
{
    public partial class UCDepartmentManagement : UserControl
    {
        DepartmentService departmentService = new DepartmentService();

        private List<Department> allDepartments;
        private string currentSearchText = "";
        private List<Department> filteredDepartments = new List<Department>();
        public UCDepartmentManagement()
        {
            InitializeComponent();
            ApplyStyle.DataGridViewStyle(departmentDataGridView);
            LoadData();
        }
        public void LoadData()
        {
            allDepartments = departmentService.getAllDepartment();

            departmentDataGridView.DataSource = allDepartments;
        }
        private void addNewDepartmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            addDepartmentForm addDepartmentForm = new addDepartmentForm();
            addDepartmentForm.ShowDialog();
            LoadData();
        }

        private void editCurrentDepartmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (departmentDataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = departmentDataGridView.SelectedRows[0];
                int DepartmentId = Convert.ToInt32(selectedRow.Cells["DepartmentId"].Value);
                editDepartmentForm editDepartmentForm = new editDepartmentForm(DepartmentId);
                editDepartmentForm.ShowDialog();
                LoadData();
            }
            else
            {
                MessageBox.Show("يجب تحديد الدكتور اولاً",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                        );
            }
        }

        private void deleteCurrentDepartmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (departmentDataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = departmentDataGridView.SelectedRows[0];
                string DepartmentName = selectedRow.Cells["DepartmentName"].Value.ToString();
                int DepartmentId = int.Parse(selectedRow.Cells["DepartmentId"].Value.ToString());
                DialogResult deleteResult = MessageBox.Show("\nهل انت متاكد من حذف القسم" + "\n" + DepartmentName + "\n" + "الذي رقمه" + "\n" + DepartmentId,
                    "تنبيه",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2,
                    MessageBoxOptions.RightAlign
                    );

                if (deleteResult == DialogResult.Yes)
                {
                    bool deleteDepartmentSuccess = departmentService.DeleteDepartment(DepartmentId);
                    if (deleteDepartmentSuccess)
                    {
                        MessageBox.Show("تم حذف قسم " + "\n" + DepartmentName,
                        "تم",
                        MessageBoxButtons.OK
                        );
                    }
                    else
                    {
                        MessageBox.Show("حدثة مشكله ولم يتم حذف القسم",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                        );
                    }
                }
            }
            else
            {
                MessageBox.Show("يجب تحديد قسم اولاً",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                        );

            }

            LoadData();
        }

        private void ApplyFilters()
        {
            IEnumerable<Department> query = allDepartments;

            // فلترة حسب الاسم (إذا النص غير فارغ)
            if (currentSearchText != null && currentSearchText.Trim() != "")
            {
                // تحويل نص البحث إلى أحرف صغيرة
                string lowerSearch = currentSearchText.ToLower();

                // تصفية الكورسات بناءً على ما إذا كان اسم الكورس يحتوي على نص البحث
                query = query.Where(c =>
                {
                    // تحويل اسم الكورس إلى أحرف صغيرة
                    string usersNameLower = c.DepartmentName.ToLower();

                    // التحقق هل الاسم يحتوي على نص البحث
                    bool containsSearch = usersNameLower.Contains(lowerSearch);

                    // إرجاع النتيجة
                    return containsSearch;
                });
            }

            filteredDepartments = query.ToList();

            departmentDataGridView.DataSource = null;
            departmentDataGridView.DataSource = filteredDepartments;
        }

        private void departmentDataGridView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            departmentDataGridView.ClearSelection();
            ApplyStyle.DataGridViewNamed(departmentDataGridView);
        }

        private void departmentSercheBox_TextChanged(object sender, EventArgs e)
        {
            currentSearchText = departmentSercheBox.Text;
            ApplyFilters();
        }
    }
}

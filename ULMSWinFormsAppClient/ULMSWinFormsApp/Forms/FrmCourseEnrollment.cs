using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ULMSWinFormsApp.Models;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmCourseEnrollment : Form
    {
        public FrmCourseEnrollment()
        {
            InitializeComponent();
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            // Fixed Input Validation Logic
            string StudentId = txtEnrollStudentId.Text.Trim();
            string StudentName = txtEnrollStudentName.Text.Trim();
            string CourseName = cmbCourse.Text.Trim();
            string Semester = cmbSemester.Text.Trim();

            if (string.IsNullOrEmpty(StudentId))
            {
                MessageBox.Show("Student ID is required.");
                txtEnrollStudentId.Focus();
                return;
            }
            if (string.IsNullOrEmpty(StudentName))
            {
                MessageBox.Show("Student Name is required.");
                txtEnrollStudentName.Focus();
                return;
            }
            if (string.IsNullOrEmpty(CourseName))
            {
                MessageBox.Show("Course selection is required.");
                cmbCourse.Focus();
                return;
            }
            if (string.IsNullOrEmpty(Semester))
            {
                MessageBox.Show("Semester selection is required.");
                cmbSemester.Focus();
                return;
            }
            Enrollment enrollment = new Enrollment
            {
                StudentId = StudentId,
                StudentName = StudentName,
                CourseName = CourseName,
                Semester = Semester
            };

            txtEnrollmentOutput.Text =
                "Enrollment completed successfully!" + Environment.NewLine +
                "Student ID: " + enrollment.StudentId + Environment.NewLine +
                "Student Name: " + enrollment.StudentName + Environment.NewLine +
                "Course: " + enrollment.CourseName + Environment.NewLine +
                "Semester: " + enrollment.Semester;
        }

        private void btnClearEnrollment_Click(object sender, EventArgs e)
        {
            txtEnrollStudentId.Clear();
            txtEnrollStudentName.Clear();
            cmbCourse.SelectedIndex = -1;
            cmbSemester.SelectedIndex = -1;
            txtEnrollmentOutput.Clear();
            txtEnrollStudentId.Focus();
        }

        private void btnBackEnrollment_Click(object sender, EventArgs e)
        {
            this.Close();
        }



    }
}

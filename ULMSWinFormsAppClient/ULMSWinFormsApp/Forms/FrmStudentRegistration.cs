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
    public partial class FrmStudentRegistration : Form
    {
        public FrmStudentRegistration()
        {
            InitializeComponent();
        }


        private void btnSaveStudent_Click(object sender, EventArgs e)
        {
            string studentId = txtStudentId.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string programme = cmbProgramme.Text.Trim();

            int age;

            if(string.IsNullOrWhiteSpace(studentId))
            {
                MessageBox.Show("Valid Student ID is required");
                return;
            }

            if(string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Full Name is required");
                return;
            }

            if(string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                MessageBox.Show("Valid Email is required");
                return;
            }

            if(!int.TryParse(txtAge.Text.Trim(), out age) || age <= 0)
            {
                MessageBox.Show("Valid Age is required");
                return;
            }

            if(string.IsNullOrWhiteSpace(programme))
            {
                MessageBox.Show("Programme is required");
                return;
            }
            
            Student student = new Student
            {
                StudentId = studentId,
                FullName = fullName,
                Email = email,
                Age = age,
                Programme = programme
            };

            txtStudentOutput.Text =
                "Student saved successfully!" + Environment.NewLine +
                "Student ID: " + student.StudentId + Environment.NewLine +
                "Full Name: " + student.FullName + Environment.NewLine +
                "Email: " + student.Email + Environment.NewLine +
                "Age: " + student.Age + Environment.NewLine +
                "Programme: " + student.Programme;
        }

        private void btnClearStudent_Click(object sender, EventArgs e)
        {
            txtStudentId.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtAge.Clear();
            cmbProgramme.SelectedIndex = -1;
            txtStudentOutput.Clear();
            txtStudentId.Focus();
        }

        //Add Back button to return to dashboard
        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}

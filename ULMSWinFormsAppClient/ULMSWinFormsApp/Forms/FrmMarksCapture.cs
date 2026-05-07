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
    public partial class FrmMarksCapture : Form
    {
        public FrmMarksCapture()
        {
            InitializeComponent();
        }

        private void btnCalculateResults_Click(object sender, EventArgs e)
        {
            // Fixed input validation
            string studentId = txtMarkStudentId.Text.Trim();
            string studentName = txtMarkStudentName.Text.Trim();

            double subject1, subject2, subject3;

            List<string> errors = new List<string>();

            if(string .IsNullOrEmpty(studentId) )
            {
                errors.Add("Student ID cannot be empty.");
            }
            if(string.IsNullOrWhiteSpace(studentName) )
            {
                errors.Add("Student Name cannot be empty.");
            }
            if(!double.TryParse(txtSubject1.Text, out subject1) || subject1 < 0 || subject1 > 100)
            {
                errors.Add("Subject 1 must be a number between 0 and 100.");
            }
            if (!double.TryParse(txtSubject2.Text, out subject2) || subject2 < 0 || subject2 > 100)
            {
                errors.Add("Subject 2 must be a number between 0 and 100.");
            }
            if (!double.TryParse(txtSubject3.Text, out subject3) || subject3 < 0 || subject3 > 100)
            {
                errors.Add("Subject 3 must be a number between 0 and 100.");
            }
            if(errors.Count > 0)
            {
                MessageBox.Show(string.Join("\n", errors));
                return;
            }

            MarkRecord record = new MarkRecord
            {
                StudentId = studentId,
                StudentName = studentName,
                Subject1 = subject1,
                Subject2 = subject2,
                Subject3 = subject3
            };

            // Fixed Average Calculation
            record.Average = (record.Subject1 + record.Subject2 + record.Subject3) / 3;

            if (record.Average >= 50)
            {
                record.ResultStatus = "PASS";
            }
            else
            {
                record.ResultStatus = "FAIL";
            }

            txtMarksOutput.Text =
                "Marks processed successfully!" + Environment.NewLine +
                "Student ID: " + record.StudentId + Environment.NewLine +
                "Student Name: " + record.StudentName + Environment.NewLine +
                "Subject 1: " + record.Subject1 + Environment.NewLine +
                "Subject 2: " + record.Subject2 + Environment.NewLine +
                "Subject 3: " + record.Subject3 + Environment.NewLine +
                "Average: " + record.Average + Environment.NewLine +
                "Final Result: " + record.ResultStatus;
        }

        private void btnClearMarks_Click(object sender, EventArgs e)
        {
            txtMarkStudentId.Clear();
            txtMarkStudentName.Clear();
            txtSubject1.Clear();
            txtSubject2.Clear();
            txtSubject3.Clear();
            txtMarksOutput.Clear();
            txtMarkStudentId.Focus();
        }

        private void btnBackMarks_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}

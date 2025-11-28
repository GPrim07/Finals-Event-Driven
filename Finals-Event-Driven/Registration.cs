using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Finals_Event_Driven
{
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
        }



        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentID.Text)) || string.IsNullOrWhiteSpace(txtLastName.Text))
           {
                MessageBox.Show("Please fill out all fields.", "Input Error");
                return;
            }
            if (!int.TryParse(txtStudentID.Text, out int studentID))
            {
                MessageBox.Show("Student ID must a Valid.", "Input Error");
                return;

            }
            if (!int.TryParse(txtAge.Text, out int age))
            {
                MessageBox.Show("Age must a Valid number.", "Input Error");
                return;
            }

            bool success = ClubQuery.RegisterStudent(
                studentID,
                txtLastName.Text,
                txtFirstName.Text,
                txtMiddleName.Text,
                age,
                cbGender.Text,
                cbProg.Text,
                );
            if (success)
            {
                MessageBox.Show("Member succesfully registered!", "Success", MessageBoxIcon.Information);
                LoadClubMembers();
            } 

            }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            FrmUpdateMember updateForm = new FrmUpdateMember(clubQuery);
            updateForm.ShowDialog();

            LoadClubMembers();
        }
    }
    }

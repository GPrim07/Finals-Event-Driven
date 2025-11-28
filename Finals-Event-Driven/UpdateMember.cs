using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Finals_Event_Driven
{
    public partial class UpdateMember : Form
    {
        public UpdateMember()
        {
            InitializeComponent();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
             if (cbStudentID.SelectedItem ==  null || string.IsNullOrWhiteSpace(txtLastName))
            {
                MessageBox.Show("Please select a student and fill out  all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
             
             int studentID = Convert.ToInt32(cbStudentID.SelectedItem);
            if (!int.TryParse(txtAge.Text, out int age))
            {
                MessageBox.Show("Age must be a valid number.", "Input Error");
                return;
            }

            bool success = ClubQuery.UpdateStudent(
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
                MessageBox.Show($"Member {studentID} successfully updated!", "Sucess", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void cbStudentID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbStudentID.SelectedItem == null ) 
                return;
            int selectedID = Convert.ToInt32(cbStudentID.SelectedItem);
            SqlDataReader reader = clubQuery.GetStudentDetails(selectedID);
            
            if (reader != null && reader.Read())
            {
               txtLastName.Text = reader["LastName"].ToString();
               txtFirstName.Text = reader["FirstName"].ToString();
               txtMiddleName.Text = reader["MiddleName"].ToString();
               txtAge.Text = reader["Age"].ToString();
               cbProg.Se



            }
        }
    }
}

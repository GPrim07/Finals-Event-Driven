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
     
        private int id;
        public Registration()
        {
            InitializeComponent();
        }


        private ClubQuery clubRegistrationQuery;
        private int ID, StudentID, Age;
        private string FirstName, MiddleName, LastName, Gender, Program;

        private void Registration_Load(object sender, EventArgs e)
        {
            cbGender.Items.Add("Male");
            cbGender.Items.Add("Female");

            cbProg.Items.Add("BSIT");
            cbProg.Items.Add("BSCPE");
            cbProg.Items.Add("BSHM");
            cbProg.Items.Add("BSTM");
            cbProg.Items.Add("BSBA");

            clubRegistrationQuery = new ClubQuery();

            RefreshListOfClubMembers();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            
                RefreshListOfClubMembers();
            }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegistrationID();

            ID += 1;

            RefreshListOfClubMembers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var rowRow = dataGridM.CurrentRow;

            var updateMember = new UpdateMember();

            ID = Convert.ToInt32(rowRow.Cells["ID"].Value.ToString());
            StudentID = Convert.ToInt32(rowRow.Cells["StudentID"].Value.ToString());
            Age = Convert.ToInt32(rowRow.Cells["Age"].Value.ToString());
            FirstName = rowRow.Cells["FirstName"].Value.ToString();
            MiddleName = rowRow.Cells["MiddleName"].Value.ToString();
            LastName = rowRow.Cells["LastName"].Value.ToString();
            Gender = rowRow.Cells["Gender"].Value.ToString();
            Program = rowRow.Cells["Program"].Value.ToString();

            updateMember.SetData(ID, StudentID, LastName, FirstName, MiddleName, Age, Gender, Program);
            updateMember.ShowDialog();
        }

        public void RefreshListOfClubMembers()
        {

            clubRegistrationQuery.DisplayList();
            dataGridM.DataSource = clubRegistrationQuery.bindingSource;
        }

       

        public int RegistrationID()
        {
            ID = 0;
            var studentId = int.Parse(txtStudentID.Text.Trim());
            var firstName = txtFirstName.Text.Trim();
            var middleName = txtMiddleName.Text.Trim();
            var lastName = txtLastName.Text.Trim();

            if (!int.TryParse(txtAge.Text, out int age))
            {
                MessageBox.Show("Please enter a valid age.");
                return -1;
            }

            var gender = cbGender.SelectedItem?.ToString() ?? "";
            var program = cbProg.SelectedItem?.ToString() ?? "";

            var isSuccess = clubRegistrationQuery.RegisterStudent(ID, studentId, firstName, middleName, lastName, age, gender, program);

            if (!isSuccess)
            {
                return -1;
            }

            return ID;
        }

    }
}

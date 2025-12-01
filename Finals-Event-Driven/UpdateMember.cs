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
         private int id;

        public void SetData(int id, int studentId, string lastName, string firstName, string middleName, int age, string gender, string program)
        {
            this.id = id;
            cbStudentID.Items.Add(studentId);
            cbGender.Items.Add(gender);
            cbProg.Items.Add(program);


            txtLastName.Text = lastName;
            txtFirstName.Text = firstName;
            txtMiddleName.Text = middleName;
            txtAge.Text = age.ToString();

            cbStudentID.SelectedItem = studentId;
            cbGender.SelectedItem = gender;
            cbProg.SelectedItem = program;
        }



        private void btnConfirm_Click(object sender, EventArgs e)
        {
            using (var connection = new SqlConnection (@"Server=(LocalDB)\MSSQLLocalDB;Integrated Security=True;AttachDbFilename=C:\Users\Kobe\source\repos\Finals-Event-Driven\Finals-Event-Driven\Database1.mdf;"))
            {
                connection.Open();

                var sqlCommand = new SqlCommand("UPDATE dbo.ClubMembers SET StudentID = @StudentID, FirstName = @FirstName, MiddleName = @MiddleName, LastName = @LastName, Age = @Age, Gender = @Gender, Program = @Program WHERE Id = @Id", connection);
                sqlCommand.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = Convert.ToInt32(cbStudentID.SelectedItem.ToString());
                sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = txtFirstName.Text;
                sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = txtMiddleName.Text;
                sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = txtLastName.Text;
                sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = txtAge.Text.ToString();
                sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = cbGender.SelectedItem.ToString();
                sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = cbProg.SelectedItem.ToString();

                sqlCommand.ExecuteNonQuery();
                connection.Close();
            }


            this.Close();
        }

        private void cbStudentID_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void UpdateMember_Load(object sender, EventArgs e)
        {

            cbStudentID.Items.Add(123);
            cbStudentID.Items.Add(456);
            cbGender.Items.Add("Male");
            cbGender.Items.Add("Female");

            cbProg.Items.Add("BSIT");
            cbProg.Items.Add("BSCPE");
            cbProg.Items.Add("BSHM");
            cbProg.Items.Add("BSTM");
            cbProg.Items.Add("BSBA");
        }
    }
}

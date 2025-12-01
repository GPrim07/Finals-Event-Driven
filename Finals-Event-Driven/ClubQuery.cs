using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Finals_Event_Driven
{
    public class ClubQuery
    {

        private SqlConnection sqlConnection;
        private SqlCommand sqlCommand;
   
     

        public DataTable dataTable;
        public BindingSource bindingSource;
        private string connectionString = @"Server=(LocalDB)\MSSQLLocalDB;Integrated Security=True;AttachDbFilename=C:\Users\Kobe\source\repos\Finals-Event-Driven\Finals-Event-Driven\Database1.mdf;";


        public void DisplayList()
        {
            string ViewClubMembers = "SELECT * FROM dbo.ClubMembers";

            sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            SqlDataAdapter sqlAdapter = new SqlDataAdapter(ViewClubMembers, sqlConnection);

            dataTable = new DataTable();
            sqlAdapter.Fill(dataTable);

            if (bindingSource == null)
                bindingSource = new BindingSource();

            bindingSource.DataSource = dataTable;

        }


        public bool RegisterStudent(int id, int studentID, string lastName, string firstName, string middleName, int age, string gender, string program)
        {
            sqlCommand = new SqlCommand("INSERT INTO dbo.ClubMembers VALUES (@ID, @StudentID, @FirstName, @MiddleName, @LastName, @Age, @Gender, @Program)", sqlConnection);
            sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = id;
            sqlCommand.Parameters.Add("@RegistrationID", SqlDbType.BigInt).Value = studentID;
            sqlCommand.Parameters.Add("@StudentID", SqlDbType.VarChar).Value = studentID;
            sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = firstName;
            sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = middleName;
            sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = lastName;
            sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = age;
            sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = gender;
            sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = program;

            sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();

            return true;
        }

    }
    }

      

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ContactsDataLayer
{
    public class clsContactsData
    {

        public static bool FindContactByID(int ID, ref string FirstName, ref string LastName, ref string Email, ref string Phone, ref string Address, ref DateTime DateOfBirth, ref int CountryID, ref string ImagePath)
        {

            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(ClsConnectionString.ConnectionString);

            string query = "Select * from Contacts Where ContactID=@ID";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@ID", ID);

            try
            {

                Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {

                    ID=(int)reader[0];
                    FirstName = (string)reader[1];
                    LastName = (string)reader[2];
                    Email = reader[3] as string ?? "";
                    Phone = reader[4] as string ?? "";
                    Address = reader[5] as string ?? "";
                    DateOfBirth = (DateTime)reader[6];
                    CountryID = (int)reader[7];
                    ImagePath = reader[8] as string ?? "";

                    IsFound = true;

                }

                reader.Close();
            }

            catch (Exception e)
            {
                Console.WriteLine(e.Message);

            }

            finally
            {
                Connection.Close();
            }

            return IsFound;

        }


        public static int AddNew(string FirstName, string LastName, string Email, string Phone, string Address, DateTime DateOfBirth, int CountryID, string ImagePath)
        {
            int Result=-1;

            SqlConnection Connection = new SqlConnection(ClsConnectionString.ConnectionString);

            string query = @"
    insert into Contacts (FirstName, LastName, Email, Phone, Address, DateOfBirth, CountryID, ImagePath)
    Values (@FirstName, @LastName, @Email, @Phone, @Address, @DateOfBirth, @CountryID, @ImagePath);
    select SCOPE_IDENTITY();";


            SqlCommand cmd= new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@FirstName", FirstName);
            cmd.Parameters.AddWithValue("@LastName", LastName);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@Phone", Phone);
            cmd.Parameters.AddWithValue("@Address", Address);
            cmd.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            cmd.Parameters.AddWithValue("@CountryID", CountryID);
            cmd.Parameters.AddWithValue("@ImagePath", ImagePath);


            try
            {

                Connection.Open();

                var ID = cmd.ExecuteScalar();

                if (ID != null && int.TryParse(ID.ToString(), out int InsertoResult))
                    Result = InsertoResult;

                else
                    Result = -1;

            }

            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                Connection.Close();
            }

            return Result;
        }


        public static bool Update(int ID,string FirstName, string LastName, string Email, string Phone, string Address, DateTime DateOfBirth, int CountryID, string ImagePath)
        {

            int result = 0;

              SqlConnection Connection = new SqlConnection(ClsConnectionString.ConnectionString);

            string query = @"Update Contacts set FirstName=@FirstName, LastName=@LastName, Email=@Email, Phone=@Phone, Address=@Address, DateOfBirth=@DateOfBirth, CountryID=@CountryID, ImagePath=@ImagePath where ContactID=@ID; ";


            SqlCommand cmd= new SqlCommand(query, Connection);

            cmd.Parameters.AddWithValue("@ID", ID);
            cmd.Parameters.AddWithValue("@FirstName", FirstName);
            cmd.Parameters.AddWithValue("@LastName", LastName);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@Phone", Phone);
            cmd.Parameters.AddWithValue("@Address", Address);
            cmd.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            cmd.Parameters.AddWithValue("@CountryID", CountryID);
            cmd.Parameters.AddWithValue("@ImagePath", ImagePath);


            try
            {

                Connection.Open();

                 result = Convert.ToInt32( cmd.ExecuteNonQuery());

            }


            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            finally
            {
                Connection.Close();
            }

            return result>0;

        }


        public static bool DeleteContact(int ID)
        {

            int result = 0;

            SqlConnection Connection = new SqlConnection(ClsConnectionString.ConnectionString);

            string query = "Delete from Contacts where ContactID=@ID" ;


            SqlCommand cmd = new SqlCommand(query, Connection);

            cmd.Parameters.AddWithValue("@ID", ID);

            try
            {

                Connection.Open();

                 result = cmd.ExecuteNonQuery();

            }

            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            finally
            {
                Connection.Close();
            }

            return result > 0;

        }


        public static DataTable ContactsList()
        {

            DataTable dt= new DataTable();

            SqlConnection Connection = new SqlConnection(ClsConnectionString.ConnectionString);

            string query = "select * from Contacts";

            SqlCommand cmd = new SqlCommand(query, Connection);


            try
            {

                Connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }

            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            finally
            {
                Connection.Close();
            }
            return dt;
        }


        public static bool Exit(int ID)
        {
            int result = 0;

            SqlConnection Connection = new SqlConnection(ClsConnectionString.ConnectionString);

            string query = "select Found=1 from Contacts where ContactID=@ID";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@ID", ID);

            try
            {

                Connection.Open();

                result = Convert.ToInt32(cmd.ExecuteScalar());

            }

            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            finally
            {
                Connection.Close();
            }
            return result > 0;

        }


        }
    }

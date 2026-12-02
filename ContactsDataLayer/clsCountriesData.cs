using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ContactsDataLayer
{
   public class clsCountriesData
    {

        public static bool FindCountries(ref int ID, ref string Name)
        {

            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(ClsConnectionString.ConnectionString);

            string query = " select * from Countries where CountryID=@ID; ";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@ID", ID);


            try
            {

                Connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {

                    ID = (int)reader[0];
                    Name = (string)reader[1];

                    IsFound = true;
                }
                reader.Close();


            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            finally
            {
                Connection.Close();
            }


            return IsFound;
        }


        public static bool FindCountriesByName( ref int ID,ref string Name,string CountryName)
        {

            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(ClsConnectionString.ConnectionString);

            string query = " select * from Countries where CountryName=@CountryName; ";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@CountryName", CountryName);


            try
            {

                Connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {

                    ID = (int)reader[0];
                    Name = (string)reader[1];

                    IsFound = true;
                }
                reader.Close();


            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            finally
            {
                Connection.Close();
            }


            return IsFound;
        }


        public static int AddNew(string Name)
        {

            int ID = 0;

            SqlConnection Connection = new SqlConnection(ClsConnectionString.ConnectionString);

            string query = " insert into Countries (CountryName) Values (@Name);  Select SCOPE_IDENTITY(); ";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@Name", Name);


            try
            {

                Connection.Open();

                var result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertToID))
                    ID = InsertToID;

                else
                    return -1;
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }


            finally
            {
                Connection.Close();
            }

            return ID;

        }


        public static bool UpdateCountry(int ID,string Name)
        {

            int result = 0;

            SqlConnection Connection = new SqlConnection(ClsConnectionString.ConnectionString);

            string query = " Update Countries set CountryName= @Name where CountryID=@ID; ";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@ID", ID);
            cmd.Parameters.AddWithValue("@Name", Name);


            try
            {

                Connection.Open();

                 result = cmd.ExecuteNonQuery();

               }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }


            finally
            {
                Connection.Close();
            }

            return result>0;


        }


        public static bool Delete(int ID)
        {


            int result = 0;

            SqlConnection Connection = new SqlConnection(ClsConnectionString.ConnectionString);

            string query = " Delete from Countries where CountryID=@ID; ";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@ID", ID);


            try
            {

                Connection.Open();

                result = cmd.ExecuteNonQuery();

            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }


            finally
            {
                Connection.Close();
            }

            return result > 0;

        }


        public static DataTable List()
        {

            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(ClsConnectionString.ConnectionString);

            string query = " select * from Countries; ";

            SqlCommand cmd = new SqlCommand(query, Connection);


            try
            {

                Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                else
                {
                    return null;
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }


            finally
            {
                Connection.Close();
            }

            return dt;

        }


        public static bool CountryExit(int ID)
        {
            object result=null ;

            SqlConnection Connection = new SqlConnection(ClsConnectionString.ConnectionString);

            string query = " select Found=1 from Countries Where CountryID=@ID ; ";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@ID", ID);

            try
            {

                Connection.Open();
                 result= cmd.ExecuteScalar();
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }


            finally
            {
                Connection.Close();
            }

            return (result!=null);


        }


    }
}

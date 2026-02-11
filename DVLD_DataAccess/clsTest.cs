using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DVLD_DataAccess.clsCountryData;
using System.Net;
using System.Security.Policy;
using static System.Net.Mime.MediaTypeNames;
using System.Reflection;

namespace DVLD_DataAccess
{
    public class clsTestData
    {

        public static bool GetTestInfoByID(int TestID,
     ref int TestAppointmentID, ref bool TestResult,
     ref string Notes, ref int CreatedByUserID)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_GetTestInfoByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@TestID", TestID);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        isFound = true;

                        TestAppointmentID = (int)reader["TestAppointmentID"];
                        TestResult = (bool)reader["TestResult"];
                        Notes = reader["Notes"] == DBNull.Value ? "" : (string)reader["Notes"];
                        CreatedByUserID = (int)reader["CreatedByUserID"];
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    clsDataAccessSettings.logErrors(ex.Message);
                    isFound = false;
                }
            }

            return isFound;
        }



        public static bool GetLastTestByPersonAndTestTypeAndLicenseClass(
     int PersonID, int LicenseClassID, int TestTypeID,
     ref int TestID, ref int TestAppointmentID, ref bool TestResult,
     ref string Notes, ref int CreatedByUserID)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_GetLastTestByPersonAndTestTypeAndLicenseClass", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@PersonID", PersonID);
                command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
                command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        isFound = true;
                        TestID = (int)reader["TestID"];
                        TestAppointmentID = (int)reader["TestAppointmentID"];
                        TestResult = (bool)reader["TestResult"];
                        Notes = reader["Notes"] == DBNull.Value ? "" : (string)reader["Notes"];
                        CreatedByUserID = (int)reader["CreatedByUserID"];
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    clsDataAccessSettings.logErrors(ex.Message);
                    isFound = false;
                }
            }

            return isFound;
        }


        public static DataTable GetAllTests()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_GetAllTests", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.HasRows)
                    {
                        dt.Load(reader);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    clsDataAccessSettings.logErrors(ex.Message);
                }
            }

            return dt;
        }


        public static int AddNewTest(int TestAppointmentID, bool TestResult,
       string Notes, int CreatedByUserID)
        {
            int TestID = -1;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_AddNewTest", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                command.Parameters.AddWithValue("@TestResult", TestResult);
                command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                command.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(Notes) ? (object)Notes : DBNull.Value);
                SqlParameter outputParam = new SqlParameter("@NewTestID", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputParam);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    TestID = Convert.ToInt32(outputParam.Value);
                }
                catch (Exception ex)
                {
                    clsDataAccessSettings.logErrors(ex.Message);
                }
            }

            return TestID;
        }


        public static bool UpdateTest(int TestID, int TestAppointmentID, bool TestResult,
     string Notes, int CreatedByUserID)
        {
            bool isUpdated = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_UpdateTest", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@TestID", TestID);
                    command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                    command.Parameters.AddWithValue("@TestResult", TestResult);
                    command.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(Notes) ? (object)Notes : DBNull.Value );
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                    // إضافة باراميتر للإرجاع
                    SqlParameter returnParameter = new SqlParameter();
                    returnParameter.Direction = ParameterDirection.ReturnValue;
                    command.Parameters.Add(returnParameter);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();

                        int result = (int)returnParameter.Value;
                        if (result == 1)
                            isUpdated = true;
                        else
                            isUpdated = false;
                    }
                    catch (Exception ex)
                    {
                        clsDataAccessSettings.logErrors(ex.Message);
                        isUpdated = false;
                    }
                }
            }

            return isUpdated;
        }


        public static byte GetPassedTestCount(int LocalDrivingLicenseApplicationID)
        {
            byte PassedTestCount = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_GetPassedTestCount", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

                // تعريف الباراميتر الإخراجي
                SqlParameter outputParam = new SqlParameter("@PassedTestCount", SqlDbType.TinyInt)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputParam);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    PassedTestCount = Convert.ToByte(outputParam.Value);
                }
                catch (Exception ex)
                {
                    clsDataAccessSettings.logErrors(ex.Message);
                }
            }

            return PassedTestCount;
        }



    }
}

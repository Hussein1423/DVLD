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
using System.ComponentModel;

namespace DVLD_DataAccess
{
    public class clsLicenseData
    {

        public static bool GetLicenseInfoByID(int LicenseID, ref int ApplicationID, ref int DriverID, ref int LicenseClass,
      ref DateTime IssueDate, ref DateTime ExpirationDate, ref string Notes,
      ref float PaidFees, ref bool IsActive, ref byte IssueReason, ref int CreatedByUserID)
        {
            bool isFound = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("sp_GetLicenseInfoByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@LicenseID", LicenseID);

                    // إنشاء الـ OUTPUT parameters
                    command.Parameters.Add(new SqlParameter("@ApplicationID", SqlDbType.Int) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@DriverID", SqlDbType.Int) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@LicenseClass", SqlDbType.Int) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@IssueDate", SqlDbType.DateTime) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@ExpirationDate", SqlDbType.DateTime) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@Notes", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@PaidFees", SqlDbType.Float) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@IssueReason", SqlDbType.TinyInt) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@CreatedByUserID", SqlDbType.Int) { Direction = ParameterDirection.Output });

                    connection.Open();
                    command.ExecuteNonQuery();

                    // قراءة القيم من OUTPUT parameters
                    ApplicationID = Convert.ToInt32(command.Parameters["@ApplicationID"].Value);
                    DriverID = Convert.ToInt32(command.Parameters["@DriverID"].Value);
                    LicenseClass = Convert.ToInt32(command.Parameters["@LicenseClass"].Value);
                    IssueDate = command.Parameters["@IssueDate"].Value == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(command.Parameters["@IssueDate"].Value);
                    ExpirationDate = command.Parameters["@ExpirationDate"].Value == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(command.Parameters["@ExpirationDate"].Value);
                    Notes = command.Parameters["@Notes"].Value.ToString();
                    PaidFees = Convert.ToSingle(command.Parameters["@PaidFees"].Value);
                    IsActive = Convert.ToBoolean(command.Parameters["@IsActive"].Value);
                    IssueReason = Convert.ToByte(command.Parameters["@IssueReason"].Value);
                    CreatedByUserID = Convert.ToInt32(command.Parameters["@CreatedByUserID"].Value);

                    isFound = ApplicationID != -1; // اذا ApplicationID == -1 معناه لم يتم العثور على السجل
                }
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.logErrors(ex.Message);
                isFound = false;
            }

            return isFound;
        }


        public static DataTable GetAllLicenses()
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("sp_GetAllLicenses", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.logErrors(ex.Message);
            }

            return dt;
        }
        public static DataTable GetDriverLicenses(int DriverID)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("sp_GetDriverLicenses", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DriverID", DriverID);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.logErrors(ex.Message);
            }

            return dt;
        }


        public static int AddNewLicense(
     int ApplicationID, int DriverID, int LicenseClass,
     DateTime IssueDate, DateTime ExpirationDate, string Notes,
     float PaidFees, bool IsActive, byte IssueReason, int CreatedByUserID)
        {
            int LicenseID = -1;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("sp_AddNewLicense", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    command.Parameters.AddWithValue("@DriverID", DriverID);
                    command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
                    command.Parameters.AddWithValue("@IssueDate", IssueDate);
                    command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                    command.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(Notes) ? (object)DBNull.Value : Notes);
                    command.Parameters.AddWithValue("@PaidFees", PaidFees);
                    command.Parameters.AddWithValue("@IsActive", IsActive);
                    command.Parameters.AddWithValue("@IssueReason", IssueReason);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                    SqlParameter outputParam = new SqlParameter("@LicenseID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParam);

                    connection.Open();
                    command.ExecuteNonQuery();

                    LicenseID = Convert.ToInt32(outputParam.Value);
                }
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.logErrors(ex.Message);
            }

            return LicenseID;
        }

        public static bool UpdateLicense(
      int LicenseID, int ApplicationID, int DriverID, int LicenseClass,
      DateTime IssueDate, DateTime ExpirationDate, string Notes,
      float PaidFees, bool IsActive, byte IssueReason, int CreatedByUserID)
        {
            int rowsAffected = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("sp_UpdateLicense", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@LicenseID", LicenseID);
                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    command.Parameters.AddWithValue("@DriverID", DriverID);
                    command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
                    command.Parameters.AddWithValue("@IssueDate", IssueDate);
                    command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                    command.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(Notes) ? (object)DBNull.Value : Notes);
                    command.Parameters.AddWithValue("@PaidFees", PaidFees);
                    command.Parameters.AddWithValue("@IsActive", IsActive);
                    command.Parameters.AddWithValue("@IssueReason", IssueReason);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.logErrors(ex.Message);
            }

            return rowsAffected > 0;
        }

        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {
            int LicenseID = -1;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("sp_GetActiveLicenseIDByPersonID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

                    SqlParameter outputParam = new SqlParameter("@LicenseID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParam);

                    connection.Open();
                    command.ExecuteNonQuery();

                    if (outputParam.Value != DBNull.Value)
                        LicenseID = Convert.ToInt32(outputParam.Value);
                }
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.logErrors(ex.Message);
            }

            return LicenseID;
        }


        public static bool DeactivateLicense(int LicenseID)
        {
            bool isSuccess = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("sp_DeactivateLicense", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@LicenseID", LicenseID);

                    SqlParameter outputParam = new SqlParameter("@IsSuccess", SqlDbType.Bit)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParam);

                    connection.Open();
                    command.ExecuteNonQuery();

                    isSuccess = Convert.ToBoolean(outputParam.Value);
                }
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.logErrors(ex.Message);
            }

            return isSuccess;
        }


    }
}

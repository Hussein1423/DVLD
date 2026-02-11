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

namespace DVLD_DataAccess
{
    public class clsLicenseClassData
    {

        public static bool GetLicenseClassInfoByID(int LicenseClassID,
      out string ClassName, out string ClassDescription,
      out byte MinimumAllowedAge, out byte DefaultValidityLength, out float ClassFees)
        {
            bool isFound = false;

            ClassName = ClassDescription = string.Empty;
            MinimumAllowedAge = DefaultValidityLength = 0;
            ClassFees = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("sp_GetLicenseClassInfoByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

                    var paramClassName = new SqlParameter("@ClassName", SqlDbType.NVarChar, 100) { Direction = ParameterDirection.Output };
                    var paramClassDesc = new SqlParameter("@ClassDescription", SqlDbType.NVarChar, 250) { Direction = ParameterDirection.Output };
                    var paramMinAge = new SqlParameter("@MinimumAllowedAge", SqlDbType.TinyInt) { Direction = ParameterDirection.Output };
                    var paramValidity = new SqlParameter("@DefaultValidityLength", SqlDbType.TinyInt) { Direction = ParameterDirection.Output };
                    var paramFees = new SqlParameter("@ClassFees", SqlDbType.Float) { Direction = ParameterDirection.Output };

                    command.Parameters.Add(paramClassName);
                    command.Parameters.Add(paramClassDesc);
                    command.Parameters.Add(paramMinAge);
                    command.Parameters.Add(paramValidity);
                    command.Parameters.Add(paramFees);

                    connection.Open();
                    command.ExecuteNonQuery();

                    // قراءة القيم
                    ClassName = paramClassName.Value.ToString();
                    ClassDescription = paramClassDesc.Value.ToString();
                    MinimumAllowedAge = Convert.ToByte(paramMinAge.Value);
                    DefaultValidityLength = Convert.ToByte(paramValidity.Value);
                    ClassFees = Convert.ToSingle(paramFees.Value);

                    isFound = !string.IsNullOrEmpty(ClassName);
                }
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.logErrors(ex.Message);
            }

            return isFound;
        }



        public static bool GetLicenseClassInfoByClassName(string ClassName,
      out int LicenseClassID, out string ClassDescription,
      out byte MinimumAllowedAge, out byte DefaultValidityLength, out float ClassFees)
        {
            bool isFound = false;

            LicenseClassID = 0;
            ClassDescription = string.Empty;
            MinimumAllowedAge = DefaultValidityLength = 0;
            ClassFees = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("sp_GetLicenseClassInfoByClassName", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ClassName", ClassName);

                    var paramID = new SqlParameter("@LicenseClassID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    var paramDesc = new SqlParameter("@ClassDescription", SqlDbType.NVarChar, 250) { Direction = ParameterDirection.Output };
                    var paramMinAge = new SqlParameter("@MinimumAllowedAge", SqlDbType.TinyInt) { Direction = ParameterDirection.Output };
                    var paramValidity = new SqlParameter("@DefaultValidityLength", SqlDbType.TinyInt) { Direction = ParameterDirection.Output };
                    var paramFees = new SqlParameter("@ClassFees", SqlDbType.Float) { Direction = ParameterDirection.Output };

                    command.Parameters.Add(paramID);
                    command.Parameters.Add(paramDesc);
                    command.Parameters.Add(paramMinAge);
                    command.Parameters.Add(paramValidity);
                    command.Parameters.Add(paramFees);

                    connection.Open();
                    command.ExecuteNonQuery();

                    LicenseClassID = Convert.ToInt32(paramID.Value);
                    ClassDescription = paramDesc.Value.ToString();
                    MinimumAllowedAge = Convert.ToByte(paramMinAge.Value);
                    DefaultValidityLength = Convert.ToByte(paramValidity.Value);
                    ClassFees = Convert.ToSingle(paramFees.Value);

                    isFound = (LicenseClassID > 0);
                }
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.logErrors(ex.Message);
            }

            return isFound;
        }




        public static DataTable GetAllLicenseClasses()
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("sp_GetAllLicenseClasses", connection))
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


        public static bool UpdateLicenseClass(int LicenseClassID, string ClassName,
      string ClassDescription, byte MinimumAllowedAge, byte DefaultValidityLength, float ClassFees)
        {
            bool success = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("sp_UpdateLicenseClass", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
                    command.Parameters.AddWithValue("@ClassName", ClassName);
                    command.Parameters.AddWithValue("@ClassDescription", ClassDescription);
                    command.Parameters.AddWithValue("@MinimumAllowedAge", MinimumAllowedAge);
                    command.Parameters.AddWithValue("@DefaultValidityLength", DefaultValidityLength);
                    command.Parameters.AddWithValue("@ClassFees", ClassFees);

                    SqlParameter outputParam = new SqlParameter("@RowsAffected", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParam);

                    connection.Open();
                    command.ExecuteNonQuery();

                    success = Convert.ToInt32(outputParam.Value) > 0;
                }
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.logErrors(ex.Message);
                success = false;
            }

            return success;
        }


        public static int AddNewLicenseClass(
    string ClassName,
    string ClassDescription,
    short MinimumAllowedAge,
    short DefaultValidityLength,
    float ClassFees)
        {
            int LicenseClassID = -1;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("LicenseClasses_sp_AddNew", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@ClassName", ClassName);
                command.Parameters.AddWithValue("@ClassDescription", ClassDescription);
                command.Parameters.AddWithValue("@MinimumAllowedAge", MinimumAllowedAge);
                command.Parameters.AddWithValue("@DefaultValidityLength", DefaultValidityLength);
                command.Parameters.AddWithValue("@ClassFees", ClassFees);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        LicenseClassID = insertedID;
                    }
                }
                catch (Exception ex)
                {
                    clsDataAccessSettings.logErrors(ex.Message);
                }
            }

            return LicenseClassID;
        }




    }
}

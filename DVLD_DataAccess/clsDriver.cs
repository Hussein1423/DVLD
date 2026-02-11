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
    public class clsDriverData
    {

        public static bool GetDriverInfoByDriverID(int DriverID,
      ref int PersonID, ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool isFound = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("sp_GetDriverInfoByDriverID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Input parameter
                    command.Parameters.AddWithValue("@DriverID", DriverID);

                    // Output parameters
                    SqlParameter personParam = new SqlParameter("@PersonID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(personParam);

                    SqlParameter createdByParam = new SqlParameter("@CreatedByUserID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(createdByParam);

                    SqlParameter createdDateParam = new SqlParameter("@CreatedDate", SqlDbType.DateTime)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(createdDateParam);

                    connection.Open();
                    command.ExecuteNonQuery();

                    // إذا ما كان null معناته وجد سجل
                    if (personParam.Value != DBNull.Value)
                    {
                        isFound = true;
                        PersonID = Convert.ToInt32(personParam.Value);
                        CreatedByUserID = Convert.ToInt32(createdByParam.Value);
                        CreatedDate = Convert.ToDateTime(createdDateParam.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.logErrors(ex.Message);
                isFound = false;
            }

            return isFound;
        }

        public static bool GetDriverInfoByPersonID(int PersonID,
     ref int DriverID, ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool isFound = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("sp_GetDriverInfoByPersonID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Input parameter
                    command.Parameters.AddWithValue("@PersonID", PersonID);

                    // Output parameters
                    SqlParameter driverParam = new SqlParameter("@DriverID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(driverParam);

                    SqlParameter createdByParam = new SqlParameter("@CreatedByUserID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(createdByParam);

                    SqlParameter createdDateParam = new SqlParameter("@CreatedDate", SqlDbType.DateTime)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(createdDateParam);

                    connection.Open();
                    command.ExecuteNonQuery();

                    // إذا رجعت قيم معناته السجل موجود
                    if (driverParam.Value != DBNull.Value)
                    {
                        isFound = true;
                        DriverID = Convert.ToInt32(driverParam.Value);
                        CreatedByUserID = Convert.ToInt32(createdByParam.Value);
                        CreatedDate = Convert.ToDateTime(createdDateParam.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.logErrors(ex.Message);
                isFound = false;
            }

            return isFound;
        }

        public static DataTable GetAllDrivers()
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("sp_GetAllDrivers", connection))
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


        public static int AddNewDriver(int PersonID, int CreatedByUserID)
        {
            int DriverID = -1;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("sp_AddNewDriver", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    command.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

                    SqlParameter outputParam = new SqlParameter("@DriverID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParam);

                    connection.Open();
                    command.ExecuteNonQuery();

                    DriverID = Convert.ToInt32(outputParam.Value);
                }
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.logErrors(ex.Message);
            }

            return DriverID;
        }


        public static bool UpdateDriver(int DriverID, int PersonID, int CreatedByUserID)
        {
            int rowsAffected = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("sp_UpdateDriver", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@DriverID", DriverID);
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                clsDataAccessSettings.logErrors(ex.Message);
                return false;
            }

            return (rowsAffected > 0);
        }
    }
    }

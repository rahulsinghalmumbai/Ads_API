using Adds_API.Entities;
using Adds_API.Services.Interface;
using System.Data;
using System.Data.SqlClient;

namespace Adds_API.Services.Data
{
    public class AdsData : IAdsData
    {
        private readonly string _connectionString;
        public AdsData(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                 ?? "your-default-fallback-connection-string";
        }
        //Ads Data
              
        public async Task<ResponseEntity> AddAdsData(AdsEntity adsEntity)
        {
            ResponseEntity response = new ResponseEntity();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("Stp_UpsertAds", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@AdId", adsEntity.AdId == 0 ? DBNull.Value : adsEntity.AdId);
                        cmd.Parameters.AddWithValue("@ContentId", (object?)adsEntity.ContentId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@AddTitle", (object?)adsEntity.AddTitle ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@AdImage", (object?)adsEntity.AdImage ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@AdType", (int)adsEntity.AdType);
                        cmd.Parameters.AddWithValue("@TargetKeywords", (object?)adsEntity.TargetKeywords ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@RedirectUrl", (object?)adsEntity.RedirectUrl ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@StartDate", (object?)adsEntity.StartDate ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@EndDate", (object?)adsEntity.EndDate ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@PriorityLevel", (object?)adsEntity.PriorityLevel ?? DBNull.Value);

                        int result = await cmd.ExecuteNonQueryAsync();

                        if (result > 0 || result == -1)
                        {
                            response.Status = "Success";
                            response.Message = adsEntity.AdId > 0
                                ? "Ad updated successfully."
                                : "Ad inserted successfully.";
                        }
                        else
                        {
                            response.Status = "Success";
                            response.Message = "No record inserted or updated.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = $"Error: {ex.Message}";
            }

            return response;
        }

        public async Task<ResponseEntity> GetAdsData(long? id)
        {
            ResponseEntity response = new ResponseEntity();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("Stp_GetAds", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@AdId", (object?)id ?? DBNull.Value);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            List<AdsEntity> adsList = new List<AdsEntity>();

                            while (await reader.ReadAsync())
                            {
                                AdsEntity ad = new AdsEntity
                                {
                                    AdId = reader.GetInt64(reader.GetOrdinal("AdId")),
                                    ContentId = reader["ContentId"] as long?,
                                    ContentName = reader["ContentName"]?.ToString(),
                                    AddTitle = reader["AddTitle"]?.ToString(),
                                    AdImage = reader["AdImage"]?.ToString(),
                                    AdType = (AdType)Convert.ToInt32(reader["AdType"]),
                                    TargetKeywords = reader["TargetKeywords"]?.ToString(),
                                    RedirectUrl = reader["RedirectUrl"]?.ToString(),
                                    StartDate = reader["StartDate"] as DateTime?,
                                    EndDate = reader["EndDate"] as DateTime?,
                                    PriorityLevel = reader["PriorityLevel"] as long?,
                                    CreateAt = reader["CreateAt"] as DateTime?,
                                    UpdateAt = reader["UpdateAt"] as DateTime?
                                };

                                adsList.Add(ad);
                            }

                            if (adsList.Count > 0)
                            {
                                response.Status = "Success";
                                response.Message = id.HasValue
                                    ? "Ad fetched successfully."
                                    : "Ads list fetched successfully.";
                                response.Data = id.HasValue ? adsList.FirstOrDefault() : adsList;
                            }
                            else
                            {
                                response.Status = "Success";
                                response.Message = "No records found.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = $"Error: {ex.Message}";
            }

            return response;
        }

    }
}

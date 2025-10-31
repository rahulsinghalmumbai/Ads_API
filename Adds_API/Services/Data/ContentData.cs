using Adds_API.Entities;
using Adds_API.Services.Interface;
using System.Data;
using System.Data.SqlClient;

namespace Adds_API.Services.Data
{
    public class ContentData : IContent
    {
        private readonly string _connectionString;
        public ContentData(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? "your-default-fallback-connection-string";
        }

        public async Task<ResponseEntity> AddContent(ContentEntity ads)
        {
            ResponseEntity response = new ResponseEntity();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("Stp_UpsertContent", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@ContentId", (object)ads.ContentId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Name", (object)ads.Name ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@PhoneNumber", (object)ads.PhoneNumber ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Email", (object)ads.Email ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ProfileImage", (object)ads.ProfileImage ?? DBNull.Value);

                        int result = await cmd.ExecuteNonQueryAsync();

                        if (result > 0 || result == -1)
                        {
                            response.Status = "Success";
                            response.Message = ads.ContentId > 0
                                ? "Content updated successfully."
                                : "Content inserted successfully.";
                        }
                        else
                        {
                            response.Status = "Failed";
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

        public async Task<ResponseEntity> GetContent(long? id)
        {
            ResponseEntity response = new ResponseEntity();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("Stp_GetContent", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ContentId", (object?)id ?? DBNull.Value);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            List<ContentEntity> contentList = new List<ContentEntity>();

                            while (await reader.ReadAsync())
                            {
                                ContentEntity content = new ContentEntity
                                {
                                    ContentId = reader.GetInt64(reader.GetOrdinal("ContentId")),
                                    Name = reader["Name"]?.ToString(),
                                    PhoneNumber = reader["PhoneNumber"]?.ToString(),
                                    Email = reader["Email"]?.ToString(),
                                    ProfileImage = reader["ProfileImage"]?.ToString(),
                                    CreateAt = reader["CreateAt"] as DateTime?,
                                    UpdateAt = reader["UpdateAt"] as DateTime?
                                };

                                contentList.Add(content);
                            }

                            if (contentList.Count > 0)
                            {
                                response.Status = "Success";
                                response.Message = id.HasValue
                                    ? "Content fetched successfully."
                                    : "Content list fetched successfully.";
                                response.Data = id.HasValue ? contentList.FirstOrDefault() : contentList;
                            }
                            else
                            {
                                response.Status = "Failed";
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

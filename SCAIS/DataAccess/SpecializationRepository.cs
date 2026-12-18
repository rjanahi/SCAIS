using System;
using System.Data;
using System.Data.SqlClient;

namespace SCAIS.DataAccess
{
    public class SpecializationRepository
    {
        public DataTable GetAllSpecializations()
        {
            return DatabaseHelper.ExecuteQuery("SELECT * FROM Specializations");
        }

        public bool AddSpecialization(string name, string description)
        {
            string query = @"INSERT INTO Specializations (name, description) 
                             VALUES (@Name, @Desc)";
            SqlParameter[] parameters = {
                new SqlParameter("@Name", name),
                new SqlParameter("@Desc", description ?? (object)DBNull.Value)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteSpecialization(int specializationId)
        {
            string query = "DELETE FROM Specializations WHERE specializationId = @Id";
            return DatabaseHelper.ExecuteNonQuery(query, new SqlParameter[] { new SqlParameter("@Id", specializationId) }) > 0;
        }
        
        public bool UpdateSpecialization(int specializationId, string name, string description)
        {
            string query = @"UPDATE Specializations 
                     SET name = @Name, description = @Description 
                     WHERE specializationId = @SpecializationId";

            SqlParameter[] parameters = {
        new SqlParameter("@SpecializationId", specializationId),
        new SqlParameter("@Name", name),
        new SqlParameter("@Description", description ?? "")
    };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}

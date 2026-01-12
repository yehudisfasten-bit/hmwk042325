using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hmwk042325.data
{
    public class AdRepo
    {
        private readonly string _connectionString;
        public AdRepo(string connectionString)
        {
            _connectionString = connectionString;
        }
        public List<AdWithName> GetAds()
        {
            using var sql = new SqlConnection(_connectionString);
            using var cmd = sql.CreateCommand();
            cmd.CommandText = "select a.*,(select p.name from person p  where id = a.PersonId) as 'Person Name' from ad a";
            sql.Open();
            var reader = cmd.ExecuteReader();
            List<AdWithName> ads = new List<AdWithName>();
            while (reader.Read())
            {
                ads.Add(new AdWithName()
                {
                    Id = (int)reader["Id"],
                    Date = (DateTime)reader["Date"],
                    PhoneNumber = (string)reader["PhoneNumber"],
                    Description = (string)reader["Description"],
                    PersonId = (int)reader["PersonId"],
                    PersonName = (string)reader["Person Name"]
                });
            }
            return ads;
        }
        public List<Ad> GetAdsForAccount(int id)
        {
            using var sql = new SqlConnection(_connectionString);
            using var cmd = sql.CreateCommand();
            cmd.CommandText = "select * from Ad where PersonId = @id";
            cmd.Parameters.AddWithValue("@id", id);
            sql.Open();
            var reader = cmd.ExecuteReader();
            List<Ad> ads = new List<Ad>();
            while (reader.Read())
            {
                ads.Add(new Ad()
                {
                    Id = (int)reader["Id"],
                    Date = (DateTime)reader["Date"],
                    PhoneNumber = (string)reader["PhoneNumber"],
                    Description = (string)reader["Description"],
                    PersonId = (int)reader["PersonId"]
                });
            }
            return ads;
        }
        public void NewAd(Ad ad)
        {
            using var connection = new SqlConnection(_connectionString);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "insert into ad(date, PhoneNumber, Description, PersonId)" +
                "values(GETDATE(), @phone, @description, @personId)";
            cmd.Parameters.AddWithValue("@phone", ad.PhoneNumber);
            cmd.Parameters.AddWithValue("@description", ad.Description);
            cmd.Parameters.AddWithValue("@personId", ad.PersonId);
            connection.Open();
            cmd.ExecuteNonQuery();
        }
        public void AddPerson(Person p)
        {
            using var connection = new SqlConnection(_connectionString);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "insert into Person(Name, Email, PasswordHash)" +
                "values(@name, @email, @passwordHash)";
            cmd.Parameters.AddWithValue("@name", p.Name);
            cmd.Parameters.AddWithValue("@email", p.Email);
            cmd.Parameters.AddWithValue("@passwordHash", p.PasswordHash);
            connection.Open();
            cmd.ExecuteNonQuery();
        }
        public Person Login(string email, string password)
        {
            var user = GetByEmail(email);
            if (user == null)
            {
                return null;
            }

            bool isMatch = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            return isMatch ? user : null;
        }

        public Person GetByEmail(string email)
        {
            using var connection = new SqlConnection(_connectionString);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM Person WHERE Email = @email";
            cmd.Parameters.AddWithValue("@email", email);
            connection.Open();
            var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new Person
            {
                Id = (int)reader["Id"],
                Name = (string)reader["Name"],
                Email = (string)reader["Email"],
                PasswordHash = (string)reader["PasswordHash"]
            };

        }
        public void DeleteAd(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "delete from ad where id = @id";
            cmd.Parameters.AddWithValue("@id", id);
            connection.Open();
            cmd.ExecuteNonQuery();
        }
    }
}

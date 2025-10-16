/*
    This class create abstracts layer on how we get user information. It could be from a database,
    web service, or any other source. The main idea is to separate this logic from our main UserService,
    this makes the code more maintainable and impose seperations of concerns. while debugging this makes
    things easier as we can see what is being returned from this layer.
*/
namespace UserManagement.Services
{
    public class UserAPI
    {

        // Here we get the connection string from a config file or environment variable, instead of hardcoding it.
        private readonly string _connectionString;

        public UserAPI(UserDbService dbService)
        {
            _connectionString = dbService.ConnectionString;
        }

    // This method will give us the new user, this will handle the Db connection, 
    // so our main service does not have to deal with it.
        public async Task<User> GetUserByIdAsync(int userId)
        {
            // Here we can call a stored procedure in db to get user details.
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand("sp_GetUserById", connection);// assuming we have a stored procedure named sp_GetUserById
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@UserId", userId);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                // so here we are chekcing for nulls and returning default values if any field is null. 
                // so we dont get into crash
                return new User
                {
                    Id = reader["Id"] != DBNull.Value ? (int)reader["Id"] : 0,
                    Username = reader["Username"]?.ToString() ?? string.Empty,
                    Email = reader["Email"]?.ToString() ?? string.Empty,
                    Password = reader["Password"]?.ToString() ?? string.Empty, //eturning hash
                    CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime)reader["CreatedDate"] : DateTime.MinValue,
                    IsActive = reader["IsActive"] != DBNull.Value && (bool)reader["IsActive"],
                    Role = reader["Role"]?.ToString() ?? string.Empty
                };
            }

            return null;
        }

        public async Task<bool> ValidateUserAsync(string username, string passwordHash)
        {
            // Here we can call a stored procedure in db to validate user credentials.
            // This assumes passwords are stored as hashes and we are passing the hash to compare.
            // we are using parameterized queries to prevent SQL Injection attacks.
        
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand("sp_ValidateUser", connection) // Stored procedure
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@Username", username);
            command.Parameters.AddWithValue("@PasswordHash", passwordHash);

            var result = (int)await command.ExecuteScalarAsync();
            return result > 0;
        }


// Here as a side note, before creating a user, we should check if the username or email already exists in the system.
        public async Task<int> CreateUserAsync(string username, string email, string passwordHash)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand("sp_CreateUser", connection) // stored procedure
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@Username", username);
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@PasswordHash", passwordHash);

            // Assuming the stored procedure returns the new UserId,if not may be that can be added
            //  so we dont have to do another call to get it.
            var userId = (int)await command.ExecuteScalarAsync();
            return userId;
        }
    }
}
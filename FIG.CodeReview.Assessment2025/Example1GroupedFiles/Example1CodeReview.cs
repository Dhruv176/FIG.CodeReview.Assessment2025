using Microsoft.Data.SqlClient;

namespace UserManagement.Services
{
    public class UserServiceCodeReview
    {
        //-----removed connection string----------
        /*DB Connection strings should not be harcoded in code, as anyone who read the code, can see the DB credentials
          and impose a security risk. To store DB connection strings, configuration file should be used with environment variables
          -- another reason apart from security is that if we ever have to change the credentials, the whole application needs
          to be redeloyed, if we only use config files, only those files need to be changed and deployed.
          -----------refer to UserDbService class for an implementation.-----
        */
        private readonly UserAPI _userApi;
        private readonly PasswordHasher _passwordHasher;
        private readonly ILogger<UserServiceCodeReview> _logger; /// for better logging and tracking errors.

        public UserServiceCodeReview(UserAPI UA, PasswordHasher PH, ILogger<UserServiceCodeReview> logger)
        {
            _userApi= UA;
            _passwordHasher = PH;
            _logger = logger;
        }
        
        /*
            do we have validation on UserId? can it be a zero or negative number? Here as a good practice,
            we should validate the userId , and throw an error if <=0.( this is assuming userId can not be zero or negative)
        */
        public async Task<User> GetUserByIdAsync(int userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("Invalid userId. It must be a positive integer.", nameof(userId));
            }

            /*
               Here we have SQL Injection risk, we are using a query directly in the code, this can move to a seperate 
               API layer, which calls a store procedure within DB. refer to UserAPI class for implementation.
            */
            try
            {
                var user = await _userApi.GetUserByIdAsync(userId);
                if (user == null)
                {
                    throw new Exception("User not found");
                }
                return user;

            }

            catch(SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Database error while retrieving user with Id {UserId}", userId);
                throw new Exception("Database error occurred.", sqlEx);
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while retrieving user with Id {UserId}", userId);
                throw new Exception("An unexpected error occurred.", ex);
            }
        }
        /*
            Here we have SQL Injection risk, we are using a query directly in the code, this can move to a seperate 
            API layer, which calls a store procedure within DB. refer to UserAPI class for implementation.
            Also passwords should never be stored in plain text, they should be hashed. 
            Are these passwords hashed stored as hashed in the DB ? if yes, we need to hash the password before sending it to DB for validation.
            when the password get sent to this method, someone can log it or see it in debugger, so its a security risk.
        */
        public async Task<bool> ValidateUserAsync(string username, string password)
        {
            // we have to validate the inputs, if they are null or empty and then move forward with API call. 
           if(string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Username and password must be provided.");
            }

            // we call the API layer to validate the user.getting rid of direct DB calls from this layer.
            try{
                // hash the password before sending it to DB for validation.
                var passwordHash = _passwordHasher.Hash(password);

                var isValid = await _userApi.ValidateUserAsync(username, passwordHash);
                return isValid;
            }
            catch(SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Database error occurred while validating user with Username: {Username}", username);
                throw new Exception("Database error occurred while validating user.", sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while validating user with Username: {Username}", username);
                throw new Exception("An error occurred while validating user.", ex);
            }
        }

        /*  Here we have SQL Injection risk, we are using a query directly in the code, this can move to a seperate 
            API layer, which calls a store procedure within DB. refer to UserAPI class for implementation.
            Also passwords should never be stored in plain text, they should be hashed. 
            Are these passwords hashed stored as hashed in the DB ? if yes, we need to hash the password before sending it to DB for validation.
            when the password get sent to this method, someone can log it or see it in debugger, so its a security risk.
            Also we should validate the inputs before sending them to DB.
            This method should ideally return the created User object or at least the new user's ID instead of null.
            This makes things easier as we can see what is being returned from this layer.
            also is email allowed as empty here ? Here I am assuming email is required.
        */
        public async Task<User> CreateUserAsync(string username, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Username, email, and password must be provided.");

            // Hash the password
            var passwordHash = _passwordHasher.Hash(password);

            try
            {
                // Use API layer to create the user
                var userId = await _userApi.CreateUserAsync(username, email, passwordHash);

                // Get the full user object by using existing method in API
                var newUser = await _userApi.GetUserByIdAsync(userId);
                return newUser;
            }
            catch(SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Database error occurred while creating user with Username: {Username}", username);
                throw new Exception("Database error occurred while validating user.", sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while creating user with Username: {Username}", username);
                throw new Exception("An error occurred while validating user.", ex);
            }
        }
    }
    // Here the user class can be moved to a separate entity file, this can be a model layer.
}
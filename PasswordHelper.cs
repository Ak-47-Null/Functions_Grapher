using System;
using System.Security.Cryptography;

public static class PasswordHelper

{
    // first we specify variables that we need for the password salting to occur
    // setting a reasonable salt and hash size
    private const int salt_size = 16;
    private const int hash_size = 16;
    private const int Iterations = 600000;

    // this is a function to combine the password with salt to produce the password hash
    public static (string Hash, string Salt) Hash_passwords_together(string password_to_hash)
    {
        // 1st we generate a random salt, and then the password hash using the pbdkf2 algorithm
        byte[] salt = RandomNumberGenerator.GetBytes(salt_size);
        // this algorithm is from microsoft: https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.rfc2898derivebytes.pbkdf2?view=net-10.0
        // it's being used to ensure the databse doesn't store the plaintext password and will increase security
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password_to_hash, salt, Iterations, HashAlgorithmName.SHA256, hash_size);

        // now we convert from bytearray (which was needed for the salting operation) to string / varchar so that it can be sored in the database without error
        return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
    }



    // now we verify the password using the salt and the hash
    // set as boos because we need either a yes or a no depending on if the password is correct or incorrect
    public static bool VerifyThePassword(string password_user_entered, string hash_stored_in_db, string salt_stored_in_db)
    {
        //1st we have to convert the stored salt from string back into bytes so it can be used here by the microsof's algorithm
        byte[] salt_converted_to_bytes = Convert.FromBase64String(salt_stored_in_db);

        // now the has is to be generated using the password the user just entered
        // the parameters are coming from :https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.rfc2898derivebytes?view=net-10.0
        byte[] users_entered_hash = Rfc2898DeriveBytes.Pbkdf2(password_user_entered, salt_converted_to_bytes, Iterations, HashAlgorithmName.SHA256, hash_size);

        // now the comparison is made between the hash we just got from the user and the stored salt, to the hash we stored in the db previously on user signup
        byte[] users_original_signup_hash = Convert.FromBase64String(hash_stored_in_db);

        // using the operation from https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.cryptographicoperations.fixedtimeequals?view=net-10.0
        return CryptographicOperations.FixedTimeEquals(users_entered_hash, users_original_signup_hash);

    }
}
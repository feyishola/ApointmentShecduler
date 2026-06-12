using AppointmentScheduler.Application.Common.Interfaces;

namespace AppointmentScheduler.Infrastructure.Services;

public class PasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password); //BCrypt.Net.BCrypt is gotten from the BCrypt.Net-Next NuGet package, which provides a simple and secure way to hash passwords using the bcrypt algorithm. The HashPassword method takes a plain text password as input and returns a hashed version of the password that can be safely stored in the database. This helps protect user passwords from being exposed in case of a data breach, as the original password cannot be easily derived from the hash.
    public bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
}

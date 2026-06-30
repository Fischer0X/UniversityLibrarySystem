using UniversityLibrarySystem.Security;

namespace UniversityLibrarySystem.Services
{
    public interface IAuthService
    {
        bool Login(string username, string password, out UserRole role, out string errorMessage);
    }
}
using TourMgmtAPI.Models;
using System.Threading.Tasks;

namespace TourMgmtAPI.Services
{
    public interface IAuthService
    {
        Task<(int, string)> Registration(RegisterModel model, string role);
        Task<(int, object)> Login(LoginModel model);
    }
}
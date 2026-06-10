using AppointmentScheduler.Domain.Entities;

namespace AppointmentScheduler.Application.Common.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}

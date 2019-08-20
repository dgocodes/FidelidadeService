using FidelidadeService.Domain.Entities;
using FidelidadeService.Domain.Interfaces.Repository;
using FidelidadeService.Domain.Interfaces.Services;
using FidelidadeService.Domain.Notifications;
using FidelidadeService.Service.Services;

namespace FidelidadeService.Service
{
    public class SaldoService : BaseService<Saldo>, ISaldoService
    {
        public SaldoService(ISaldoRepository repository, NotificationContext notificationContext)
            : base(repository, notificationContext)
        {
        }
    }
}

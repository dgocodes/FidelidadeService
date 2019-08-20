using FidelidadeService.Domain.Entities;
using FidelidadeService.Domain.Interfaces.Repository;
using FidelidadeService.Domain.Interfaces.Services;
using FidelidadeService.Domain.Notifications;
using FidelidadeService.Service.Services;
using System.Linq;

namespace FidelidadeService.Service
{
    public class LojaService : BaseService<Loja>, ILojaService
    {
        public LojaService(ILojaRepository repository, NotificationContext notificationContext) 
            : base(repository, notificationContext)
        {
        }

        public Loja GetFirst()
        {
            return Get().FirstOrDefault();
        }
    }
}

using FidelidadeService.Domain.Entities;

namespace FidelidadeService.Domain.Interfaces.Services
{
    public interface ILojaService : IService<Loja>
    {
        Loja GetFirst();
    }
}

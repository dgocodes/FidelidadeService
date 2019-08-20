using FidelidadeService.Data.Context;
using FidelidadeService.Domain.Entities;
using FidelidadeService.Domain.Interfaces.Repository;

namespace FidelidadeService.Data.Repository
{
    public class SaldoRepository : BaseRepository<Saldo>, ISaldoRepository
    {
        public SaldoRepository(FidelidadeServiceContext context) : base(context)
        {
        }
    }
}

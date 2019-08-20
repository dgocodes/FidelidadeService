using FidelidadeService.Data.Context;
using FidelidadeService.Domain.Entities;
using FidelidadeService.Domain.Interfaces.Repository;

namespace FidelidadeService.Data.Repository
{
    public class LojaRepository : BaseRepository<Loja>, ILojaRepository
    {
        public LojaRepository(FidelidadeServiceContext context) : base(context)
        {
        }
    }
}

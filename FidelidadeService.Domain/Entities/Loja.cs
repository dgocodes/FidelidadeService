using System;

namespace FidelidadeService.Domain.Entities
{
    public class Loja : BaseEntity
    {
        public Loja(Guid id, string chave, string codigoLoja)
        {
            Id = (id == Guid.Empty) ? Guid.NewGuid() : id;
            Chave = chave;
            CodigoLoja = codigoLoja;
        }

        public string Chave { get; private set; }

        public string CodigoLoja { get; private set; }
    }
}

using System;

namespace FidelidadeService.Domain.Entities
{
    public class Saldo : BaseEntity
    {
        public Saldo(string cliente, int saldoPontos, decimal? saldoReais)
        {
            Id = Guid.NewGuid();
            Cliente = cliente;
            SaldoPontos = saldoPontos;
            SaldoReais = saldoReais;
        }

        public string Cliente { get; private set; }

        public int SaldoPontos { get; private set; }

        public decimal? SaldoReais { get; private set; }        
    }
}

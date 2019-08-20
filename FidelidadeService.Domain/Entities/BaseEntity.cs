using System;

namespace FidelidadeService.Domain.Entities
{
    public abstract class BaseEntity
    {
        public Guid Id { get; protected set; }
    }
}

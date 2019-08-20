using FidelidadeService.Domain.Entities;
using System;
using System.Collections.Generic;

namespace FidelidadeService.Domain.Interfaces.Repository
{
    public interface IRepository<T> where T : BaseEntity
    {
        void Insert(T obj);

        void Update(T obj);

        void Delete(Guid id);

        T Select(Guid id);

        IList<T> Select();
    }
}

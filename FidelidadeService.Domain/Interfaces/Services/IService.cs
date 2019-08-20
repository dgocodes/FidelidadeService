using FidelidadeService.Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;

namespace FidelidadeService.Domain.Interfaces.Services
{
    public interface IService<T> where T : BaseEntity
    {
        T Insert<V>(T obj) where V : AbstractValidator<T>;

        T Update<V>(T obj) where V : AbstractValidator<T>;

        void Delete(Guid id);

        T Get(Guid id);

        IList<T> Get();
    }
}

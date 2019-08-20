using FidelidadeService.Data.Context;
using FidelidadeService.Domain.Entities;
using FidelidadeService.Domain.Interfaces.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FidelidadeService.Data.Repository
{
    public abstract class BaseRepository<T> : IRepository<T> where T : BaseEntity
    {
        #region "Propriedades"

        protected readonly FidelidadeServiceContext Context;
        protected readonly DbSet<T> Entity;

        #endregion

        #region "Construtor"

        public BaseRepository(FidelidadeServiceContext context)
        {
            Context = context;
            Entity = Context.Set<T>();
        }

        #endregion
        
        #region "Métodos Padrões"

        public void Insert(T obj)
        {
            Context.Set<T>().Add(obj);
            Context.SaveChanges();
        }

        public void Update(T obj)
        {
            Context.Entry(obj).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            Context.SaveChanges();
        }

        public void Delete(Guid id)
        {
            Context.Set<T>().Remove(Select(id));
            Context.SaveChanges();
        }

        public IList<T> Select()
        {
            return Context.Set<T>().ToList();
        }

        public T Select(Guid id)
        {
            return Context.Set<T>().Find(id);
        }  

        #endregion
    }
}


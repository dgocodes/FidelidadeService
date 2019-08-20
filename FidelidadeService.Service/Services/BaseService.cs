using FidelidadeService.Domain.Entities;
using FidelidadeService.Domain.Interfaces.Repository;
using FidelidadeService.Domain.Interfaces.Services;
using FidelidadeService.Domain.Notifications;
using FluentValidation;
using System;
using System.Collections.Generic;

namespace FidelidadeService.Service.Services
{
    public abstract class BaseService<T> : IService<T> where T : BaseEntity
    {
        protected readonly IRepository<T> _repository;
        protected readonly NotificationContext _notificationContext;

        public BaseService(IRepository<T> repository, NotificationContext notificationContext)
        {
            _repository = repository;
            _notificationContext = notificationContext;
        }

        public T Insert<V>(T obj) where V : AbstractValidator<T>
        {
            Validate(obj, Activator.CreateInstance<V>());

            _repository.Insert(obj);
            return obj;
        }

        public T Update<V>(T obj) where V : AbstractValidator<T>
        {
            Validate(obj, Activator.CreateInstance<V>());

            _repository.Update(obj);
            return obj;
        }

        public void Delete(Guid id)
        {
            if (id == Guid.Empty)
                _notificationContext.AddNotification("O id não foi fornecido");

            _repository.Delete(id);
        }

        public IList<T> Get() => _repository.Select();

        public T Get(Guid id)
        {
            if (id == Guid.Empty)
                _notificationContext.AddNotification("O id não foi fornecido");

            return _repository.Select(id);
        }

        private void Validate(T obj, AbstractValidator<T> validator)
        {
            if (obj == null)
                _notificationContext.AddNotification("Forneça valores para concluir o cadastro/alteração"); 

            _notificationContext.AddNotifications(validator.Validate(obj));
        }
    }
}

using AutoMapper;
using Project.Bll.Dtos;
using Project.Bll.Managers.Abstracts;
using Project.Dal.Repositories.Abstracts;
using Project.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Bll.Managers.Concretes
{
    public abstract class BaseManager<T,U> : IManager<T,U> where T : class,IDto where U : BaseEntity
    {
        private readonly IRepository<U> _repository;
        protected readonly IMapper _mapper;
        public delegate Task<R> OperationDelegate<R>();

        protected BaseManager(IRepository<U> repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        protected async Task<R> ExecuteAsync<R>(OperationDelegate<R> operation)
        {
            try
            {
                return await operation();
            }
            catch (Exception ex)
            {
                throw new Exception("İşlem sırasında bir hata oluştu. Hata: " + ex.Message);
            }
        }

        public async Task CreateAsync(T entity)
        {
            await ExecuteAsync(async () =>
            {
                U domainEntity = _mapper.Map<U>(entity);

                domainEntity.CreatedDate = DateTime.Now;
                domainEntity.Status = Entities.Enums.DataStatus.Inserted;


                await _repository.CreateAsync(domainEntity);
                return true;
            });
        }
        public List<T> GetActives()
        {
            List<U> values = _repository.Where(x => x.Status != Entities.Enums.DataStatus.Deleted).ToList();
            return _mapper.Map<List<T>>(values);
        }
        public async Task<List<T>> GetAllAsync()
        {
            return await ExecuteAsync(async () =>
            {
                List<U> values = await _repository.GetAllAsync();
                return _mapper.Map<List<T>>(values);
            });
        }
        public async Task<T> GetByIdAsync(int id)
        {
            return await ExecuteAsync(async () =>
            {
                U value = await _repository.GetByIdAsync(id);
                return _mapper.Map<T>(value);
            });
        }
        public  List<T> GetPassives()
        {
            List<U> values = _repository.Where(x => x.Status == Entities.Enums.DataStatus.Deleted).ToList();
            return _mapper.Map<List<T>>(values);
        }
        public List<T> GetUpdateds()
        {
            List<U> values = _repository.Where(x => x.Status == Entities.Enums.DataStatus.Updated).ToList();
            return _mapper.Map<List<T>>(values);
        }
        public async Task<string> HardDeleteAsync(int id)
        {
            return await ExecuteAsync(async () =>
            {
                U originalValue = await _repository.GetByIdAsync(id);
                if (originalValue == null || originalValue.Status != Entities.Enums.DataStatus.Deleted)
                     return "Sadece bulunabilen ve pasif veriler silinebilir";
                await _repository.DeleteAsync(originalValue);
                return $"{id} id'li veri silinmiştir";
            });
        }
        public async Task<string> SoftDeleteAsync(int id)
        {
            return await ExecuteAsync(async () =>
            {
                U originalValue = await _repository.GetByIdAsync(id);
                if (originalValue == null || originalValue.Status == Entities.Enums.DataStatus.Deleted)
                    return "Veri ya zaten pasif ya da bulunamadı";
                originalValue.Status = Entities.Enums.DataStatus.Deleted;
                originalValue.DeletedDate = DateTime.Now;
                await _repository.SaveChangesAsync();
                return $"{id} id'li veri pasife cekilmiştir";
            });
        }
        public async Task UpdateAsync(T entity)
        {
            await ExecuteAsync(async () =>
            {
                U originalValue = await _repository.GetByIdAsync(entity.Id);

                U newValue = _mapper.Map<U>(entity);
                newValue.UpdatedDate = DateTime.Now;
                newValue.Status = Entities.Enums.DataStatus.Updated;
                await _repository.UpdateAsync(originalValue, newValue);
                return true;
            });
        }
    }
}

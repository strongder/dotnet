// CommonService.cs
using AppProduct.Dtos;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace AppProduct.Service
{
    public class CommonService<TEntity, TKey, TDto, TCreate, TUpdate>
        : ApplicationService
        where TEntity : class, IEntity<TKey>
    {
        protected readonly IRepository<TEntity, TKey> _repository;
        protected readonly IPermissionChecker _permissionChecker;

        public CommonService(IRepository<TEntity, TKey> repository, IPermissionChecker permissionChecker)
        {
            _repository = repository;
            _permissionChecker = permissionChecker;
        }

        public virtual async Task<TDto> CreateAsync(TCreate input)
        {
            await CheckCreatePolicyAsync();

            var entity = ObjectMapper.Map<TCreate, TEntity>(input);
            entity = await _repository.InsertAsync(entity, autoSave: true);

            return ObjectMapper.Map<TEntity, TDto>(entity);
        }

        public virtual async Task<TDto> UpdateAsync(TKey id, TUpdate input)
        {
            await CheckUpdatePolicyAsync();

            var entity = await _repository.GetAsync(id);
            ObjectMapper.Map(input, entity);
            entity = await _repository.UpdateAsync(entity, autoSave: true);

            return ObjectMapper.Map<TEntity, TDto>(entity);
        }

        public virtual async Task DeleteAsync(TKey id)
        {
            await CheckDeletePolicyAsync();

            await _repository.DeleteAsync(id);
        }

        public virtual async Task<TDto> GetAsync(TKey id)
        {
            await CheckGetPolicyAsync();

            var entity = await _repository.GetAsync(id);
            return ObjectMapper.Map<TEntity, TDto>(entity);
        }

        public virtual async Task<PagedResultDto<TDto>> GetListAsync(PageInputDto input)
        {
            await CheckGetListPolicyAsync();

            var queryable = await _repository.GetQueryableAsync();
            queryable = BuildListQuery(queryable, input);

            var totalCount = await AsyncExecuter.CountAsync(queryable);
            queryable = queryable.OrderBy(input.Sorting ?? "Id asc");

            var entities = await AsyncExecuter.ToListAsync(
                queryable.Skip(input.SkipCount).Take(input.MaxResultCount)
            );

            return new PagedResultDto<TDto>(
                totalCount,
                ObjectMapper.Map<List<TEntity>, List<TDto>>(entities)
            );
        }

        protected virtual IQueryable<TEntity> BuildListQuery(IQueryable<TEntity> queryable, PageInputDto pageInput)
        {
            return queryable;
        }

        // --- Permission check methods, virtual để override trong lớp con ---
        protected virtual Task CheckCreatePolicyAsync() => Task.CompletedTask;
        protected virtual Task CheckUpdatePolicyAsync() => Task.CompletedTask;
        protected virtual Task CheckDeletePolicyAsync() => Task.CompletedTask;
        protected virtual Task CheckGetPolicyAsync() => Task.CompletedTask;
        protected virtual Task CheckGetListPolicyAsync() => Task.CompletedTask;
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBookingPlatform.Domain.Interfaces;
using ServiceBookingPlatform.Infrastructure.Persistence.Data;
using ServiceBookingPlatform.Infrastructure.Persistence.Exceptions;
using System.Linq;
using System.Linq.Expressions;

namespace ServiceBookingPlatform.Infrastructure.Persistence.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;
        protected readonly DbSet<T> _dbSet;
        protected readonly ILogger<GenericRepository<T>> _logger;
        private readonly string _entityTypeName;

        public GenericRepository(ApplicationDbContext context, ILogger<GenericRepository<T>> logger)
        {
            _context = context;
            _dbSet = context.Set<T>();
            _logger = logger;
            _entityTypeName = typeof(T).Name;
        }

        public async Task<T> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _dbSet.FindAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Entity not found: {EntityType} ID {EntityId}", _entityTypeName, id);
                    throw new DataAccessException(id, _entityTypeName);
                }
                return entity;
            }
            catch (DataAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get {EntityType} by ID: {Id}", _entityTypeName, id);
                throw new DataAccessException($"Failed to get {_entityTypeName} by ID", ex);
            }
        }

        public async Task<T> GetByIdAsyncAsNoTracking(int id)
        {
            try
            {
                var entity = await _dbSet
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);

                if (entity == null)
                {
                    _logger.LogWarning("Entity not found (AsNoTracking): {EntityType} ID {EntityId}", _entityTypeName, id);
                    throw new DataAccessException(id, _entityTypeName);
                }
                return entity;
            }
            catch (DataAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get {EntityType} by ID (AsNoTracking): {Id}", _entityTypeName, id);
                throw new DataAccessException($"Failed to get {_entityTypeName} by ID", ex);
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            try
            {
                return await _dbSet.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get all {EntityType}s", _entityTypeName);
                throw new DataAccessException($"Failed to get all {_entityTypeName}s", ex);
            }
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            try
            {
                return await _dbSet.Where(predicate).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to find {EntityType}s with predicate", _entityTypeName);
                throw new DataAccessException($"Failed to find {_entityTypeName}s", ex);
            }
        }

        public async Task<(bool Success, int Id)> AddAsync(T entity)
        {
            try
            {
                await _dbSet.AddAsync(entity);

                var idProperty = typeof(T).GetProperty("Id");
                var id = (int?)idProperty?.GetValue(entity) ?? 0;

                return (true, id);
            }
            catch (DbUpdateException ex) when (IsDuplicateEntry(ex))
            {
                _logger.LogWarning(ex, "Duplicate entry detected for {EntityType}", _entityTypeName);
                throw new DataAccessException("Key", "Unknown", _entityTypeName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add {EntityType}", _entityTypeName);
                throw new DataAccessException($"Failed to add {_entityTypeName}", ex);
            }
        }

        public async Task UpdateAsync(T entity)
        {
            try
            {
                _dbSet.Update(entity);

            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, "Concurrency conflict updating {EntityType}", _entityTypeName);
                throw new DataAccessException($"Concurrency conflict updating {_entityTypeName}", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update {EntityType}", _entityTypeName);
                throw new DataAccessException($"Failed to update {_entityTypeName}", ex);
            }
        }

        public async Task DeleteAsync(T entity)
        {
            try
            {
                _dbSet.Remove(entity);

            }
            catch (DbUpdateException ex) when (IsForeignKeyViolation(ex))
            {
                _logger.LogWarning(ex, "Foreign key violation when deleting {EntityType}", _entityTypeName);
                throw new DataAccessException($"Cannot delete {_entityTypeName} because it is referenced by other entities", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete {EntityType}", _entityTypeName);
                throw new DataAccessException($"Failed to delete {_entityTypeName}", ex);
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            try
            {
                var entity = await _dbSet.FindAsync(id);
                return entity != null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to check existence of {EntityType} ID {Id}", _entityTypeName, id);
                throw new DataAccessException($"Failed to check existence of {_entityTypeName}", ex);
            }
        }

        public async Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            Expression<Func<T, bool>>? predicate = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null)
        {
            try
            {
                if (pageNumber < 1) pageNumber = 1;
                if (pageSize < 1) pageSize = 10;
                if (pageSize > 100) pageSize = 100;

                IQueryable<T> query = _dbSet;

                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                var totalCount = await query.CountAsync();

                if (orderBy != null)
                {
                    query = orderBy(query);
                }
                else
                {
                    query = query.OrderBy(e => EF.Property<int>(e, "Id"));
                }

                var items = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return (items, totalCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get paged {EntityType}s. Page: {PageNumber}, Size: {PageSize}",
                    _entityTypeName, pageNumber, pageSize);
                throw new DataAccessException($"Failed to get paged {_entityTypeName}s", ex);
            }
        }

        private bool IsDuplicateEntry(DbUpdateException ex)
        {
            return ex.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx &&
                   (sqlEx.Number == 2601 || sqlEx.Number == 2627);
        }

        private bool IsForeignKeyViolation(DbUpdateException ex)
        {
            return ex.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx &&
                   sqlEx.Number == 547;
        }
    }
}
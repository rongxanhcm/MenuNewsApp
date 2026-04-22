using MenuNewsApp.Application.Common.Interfaces;
using MenuNewsApp.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MenuNewsApp.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<List<T>> GetAllAsync(CancellationToken cancellationToken)
            => await _dbSet.ToListAsync(cancellationToken);

        public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken)
            => await _dbSet.FindAsync(new object[] { id }, cancellationToken);

        public async Task AddAsync(T entity, CancellationToken cancellationToken)
            => await _dbSet.AddAsync(entity, cancellationToken);
        // NewsRepository.cs (Infrastructure)
        public async Task<List<News>> GetAllWithMenuAsync(CancellationToken cancellationToken)
        {
            return await _context.News
                .Include(n => n.Menu)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken)
        {
            return await _dbSet.AnyAsync(predicate, cancellationToken);
        }
        public void Update(T entity)
            => _dbSet.Update(entity);

        public void Delete(T entity)
            => _dbSet.Remove(entity);

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            // Mở Transaction: Bắt đầu theo dõi sự thay đổi
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var result = await _context.SaveChangesAsync(cancellationToken);

                // Nếu code chạy đến đây an toàn -> Chốt lưu vào ổ cứng
                await transaction.CommitAsync(cancellationToken);
                return result;
            }
            catch (Exception)
            {
                // Nếu có lỗi giữa chừng -> Quay xe, xóa sạch thao tác nãy giờ
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}

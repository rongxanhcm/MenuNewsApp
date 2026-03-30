using MenuNewsApp.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace MenuNewsApp.Infrastructure.Interceptors
{
    public class AuditableEntitySaveChangesInterceptor : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            var context = eventData.Context;
            if (context == null) return base.SavingChangesAsync(eventData, result, cancellationToken);

            // Quét toàn bộ các thực thể đang chuẩn bị được lưu vào DB
            foreach (var entry in context.ChangeTracker.Entries<BaseAuditableEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.Created = DateTimeOffset.UtcNow;
                    entry.Entity.CreatedBy = "System"; // Ở dự án thực tế, chữ "System" sẽ được thay bằng ID của User đang đăng nhập lấy từ JWT Token.
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.LastModified = DateTimeOffset.UtcNow;
                    entry.Entity.LastModifiedBy = "System";
                }
            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}
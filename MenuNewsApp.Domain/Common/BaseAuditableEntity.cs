using System;

namespace MenuNewsApp.Domain.Common
{
    // abstract class để các Entity khác kế thừa, không được khởi tạo trực tiếp
    public abstract class BaseAuditableEntity
    {
        public DateTimeOffset Created { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset? LastModified { get; set; }
        public string? LastModifiedBy { get; set; }
    }
}
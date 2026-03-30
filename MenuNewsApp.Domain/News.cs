using MenuNewsApp.Domain.Common;
using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace MenuNewsApp.Domain
    {
        public class News : BaseAuditableEntity
        {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Content { get; set; } = string.Empty;

            // Khóa ngoại (Foreign Key) trỏ về bảng Cha
            public int MenuId { get; set; }
            public Menu? Menu { get; set; }
        }
    }

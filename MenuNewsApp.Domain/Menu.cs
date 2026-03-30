using MenuNewsApp.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MenuNewsApp.Domain
{
    public class Menu : BaseAuditableEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Bảng Cha: 1 Menu có chứa NHIỀU News (Danh sách News)
        public ICollection<News> News { get; set; } = new List<News>();
    }
}

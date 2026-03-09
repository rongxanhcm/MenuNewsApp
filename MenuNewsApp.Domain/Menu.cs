using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MenuNewsApp.Domain
{
    public class Menu
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Bảng Cha: 1 Menu có chứa NHIỀU News (Danh sách News)
        public ICollection<News> Newslist { get; set; } = new List<News>();
    }
}

using System;
using System.Collections.Generic;

namespace MenuNewsApp.Infrastructure.GeneratedDbFirst;

public partial class Menu
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public virtual ICollection<News> News { get; set; } = new List<News>();
}

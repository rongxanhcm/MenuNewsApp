using System;
using System.Collections.Generic;

namespace MenuNewsApp.Infrastructure.GeneratedDbFirst;

public partial class News
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public int MenuId { get; set; }

    public virtual Menu Menu { get; set; } = null!;
}

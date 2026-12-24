using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class PartCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual ICollection<Part> Parts { get; set; } = new List<Part>();
}

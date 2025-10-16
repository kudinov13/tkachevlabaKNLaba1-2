using System;
using System.Collections.Generic;

namespace TkachevLaba2.Models;

public partial class TechType
{
    public int Id { get; set; }

    public string Value { get; set; } = null!;

    public virtual ICollection<TechModel> TechModels { get; set; } = new List<TechModel>();
}

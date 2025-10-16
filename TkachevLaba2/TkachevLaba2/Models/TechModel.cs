using System;
using System.Collections.Generic;

namespace TkachevLaba2.Models;

public partial class TechModel
{
    public int Id { get; set; }

    public string Value { get; set; } = null!;

    public int TechType { get; set; }

    public virtual ICollection<Request> Requests { get; set; } = new List<Request>();

    public virtual TechType TechTypeNavigation { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace TkachevLaba2.Models;

public partial class Part
{
    public int Id { get; set; }

    public string Value { get; set; } = null!;

    public virtual ICollection<RequestPart> RequestParts { get; set; } = new List<RequestPart>();
}

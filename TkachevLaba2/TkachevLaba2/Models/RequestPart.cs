using System;
using System.Collections.Generic;

namespace TkachevLaba2.Models;

public partial class RequestPart
{
    public int Id { get; set; }

    public int RequestId { get; set; }

    public int PartId { get; set; }

    public virtual Part Part { get; set; } = null!;

    public virtual Request Request { get; set; } = null!;
}

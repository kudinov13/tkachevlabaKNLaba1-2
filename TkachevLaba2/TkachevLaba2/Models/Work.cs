using System;
using System.Collections.Generic;

namespace TkachevLaba2.Models;

public partial class Work
{
    public int CommentId { get; set; }

    public string Message { get; set; } = null!;

    public int MasterId { get; set; }

    public int RequestId { get; set; }

    public virtual Master Master { get; set; } = null!;

    public virtual Request Request { get; set; } = null!;
}

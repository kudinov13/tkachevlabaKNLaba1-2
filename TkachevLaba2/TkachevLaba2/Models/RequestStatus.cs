using System;
using System.Collections.Generic;

namespace TkachevLaba2.Models;

public partial class RequestStatus
{
    public int Id { get; set; }

    public string Value { get; set; } = null!;

    public virtual ICollection<Request> Requests { get; set; } = new List<Request>();
}

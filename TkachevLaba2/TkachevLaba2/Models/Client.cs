using System;
using System.Collections.Generic;

namespace TkachevLaba2.Models;

public partial class Client
{
    public int Id { get; set; }

    public string Fio { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual ICollection<Request> Requests { get; set; } = new List<Request>();
}

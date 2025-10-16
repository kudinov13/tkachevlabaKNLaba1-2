using System;
using System.Collections.Generic;

namespace TkachevLaba2.Models;

public partial class Master
{
    public int Id { get; set; }

    public string Fio { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual ICollection<Work> Works { get; set; } = new List<Work>();
}

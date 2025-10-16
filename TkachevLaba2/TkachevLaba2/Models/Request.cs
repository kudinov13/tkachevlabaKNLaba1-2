using System;
using System.Collections.Generic;

namespace TkachevLaba2.Models;

public partial class Request
{
    public int RequestId { get; set; }

    public DateOnly StartDate { get; set; }

    public int HomeTechModel { get; set; }

    public string ProblemDescryption { get; set; } = null!;

    public int RequestStatus { get; set; }

    public DateOnly? CompletionDate { get; set; }

    public int ClientId { get; set; }

    public virtual Client Client { get; set; } = null!;

    public virtual TechModel HomeTechModelNavigation { get; set; } = null!;

    public virtual ICollection<RequestPart> RequestParts { get; set; } = new List<RequestPart>();

    public virtual RequestStatus RequestStatusNavigation { get; set; } = null!;

    public virtual ICollection<Work> Works { get; set; } = new List<Work>();
}

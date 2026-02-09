using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Role
{
    public int Rlesysid { get; set; }

    public string Rleid { get; set; } = null!;

    public string Rlename { get; set; } = null!;

    public string Rlestssvcode { get; set; } = null!;

    public int Rlecreatedbyusrsysid { get; set; }

    public DateTime Rlecreatedon { get; set; }

    public int? Rlemodifiedbyusrsysid { get; set; }

    public DateTime? Rlemodifiedon { get; set; }

    public virtual ICollection<Systemaccessright> Systemaccessrights { get; set; } = new List<Systemaccessright>();

    public virtual ICollection<Userrole> Userroles { get; set; } = new List<Userrole>();
}

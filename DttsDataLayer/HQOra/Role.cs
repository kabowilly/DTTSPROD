using System;
using System.Collections.Generic;

namespace DttsDataLayer.HQOra;

public partial class Role
{
    public int Rlesysid { get; set; }

    public string Rleid { get; set; } = null!;

    public string Rlename { get; set; } = null!;

    public string Rlestssvcode { get; set; } = null!;

    public decimal Rlecreatedbyusrsysid { get; set; }

    public DateTime Rlecreatedon { get; set; }

    public decimal? Rlemodifiedbyusrsysid { get; set; }

    public DateTime? Rlemodifiedon { get; set; }

    public string? Rlecode { get; set; }

    public virtual User Rlecreatedbyusrsys { get; set; } = null!;

    public virtual User? Rlemodifiedbyusrsys { get; set; }

    public virtual ICollection<Systemaccessright> Systemaccessrights { get; set; } = new List<Systemaccessright>();

    public virtual ICollection<Userrole> Userroles { get; set; } = new List<Userrole>();
}

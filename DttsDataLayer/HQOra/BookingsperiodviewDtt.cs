using System;
using System.Collections.Generic;

namespace DttsDataLayer.HQOra;

public partial class BookingsperiodviewDtt
{
    public int Htbtlsysid { get; set; }

    public string Tlcode { get; set; } = null!;

    public string Tlname { get; set; } = null!;

    public DateTime Htbdate { get; set; }

    public string Htbtimeslot { get; set; } = null!;

    public string Dlccode { get; set; } = null!;

    public string Dlcdesc { get; set; } = null!;

    public string Cndid { get; set; } = null!;

    public string Cndidtype { get; set; } = null!;

    public string Cndisliterate { get; set; } = null!;

    public string? Gender { get; set; }

    public string Cndfirstname { get; set; } = null!;

    public string Cndsurname { get; set; } = null!;

    public DateTime Cndbirthdate { get; set; }

    public decimal? Cndage { get; set; }

    public long Cndsysid { get; set; }

    public int Htbsysid { get; set; }

    public string? Language { get; set; }
}

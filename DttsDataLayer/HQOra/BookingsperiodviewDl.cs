using System;
using System.Collections.Generic;

namespace DttsDataLayer.HQOra;

public partial class BookingsperiodviewDl
{
    public decimal? Htbtlsysid { get; set; }

    public string Tlcode { get; set; } = null!;

    public string Tlname { get; set; } = null!;

    public DateTime? Htbdate { get; set; }

    public string? Htbtimeslot { get; set; }

    public decimal? Dlclasssysid { get; set; }

    public string? Dlccode { get; set; }

    public string Dlcdesc { get; set; } = null!;

    public string? Cndid { get; set; }

    public string? Cndidtype { get; set; }

    public string? Cndisliterate { get; set; }

    public string? Gender { get; set; }

    public string? Cndfirstname { get; set; }

    public string? Cndsurname { get; set; }

    public DateTime? Cndbirthdate { get; set; }

    public decimal? Cndage { get; set; }

    public decimal? Cndsysid { get; set; }

    public decimal? Htbsysid { get; set; }

    public string? Language { get; set; }
}

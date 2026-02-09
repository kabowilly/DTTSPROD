using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Theorytestcancelledview
{
    public string? Cndname { get; set; }

    public string? Gender { get; set; }

    public long Tcdsysid { get; set; }

    public long Tcdhtbsysid { get; set; }

    public long Tcdcancelledbyusrsysid { get; set; }

    public DateTime Tcdcancelledon { get; set; }

    public string Tcdreasons { get; set; } = null!;

    public int Htbtlsysid { get; set; }

    public DateTime Htbdate { get; set; }

    public string Htbtimeslot { get; set; } = null!;

    public string? Dlcdesc { get; set; }

    public string? Cndid { get; set; }

    public DateTime? Cndbirthdate { get; set; }

    public byte? Cndage { get; set; }

    public string? Tlcode { get; set; }

    public string? Tlname { get; set; }

    public string? Dlccode { get; set; }
}

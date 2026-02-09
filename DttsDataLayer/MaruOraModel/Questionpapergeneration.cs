using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Questionpapergeneration
{
    public long Qpgsysid { get; set; }

    public int Qpghtbtlsysid { get; set; }

    public DateTime Qpghtbdate { get; set; }

    public string Qpghtbtimeslot { get; set; } = null!;

    public int Qpghtbdlcsysid { get; set; }

    public string? Qpgstssvcode { get; set; }

    public int? Qpggeneratedusrsysid { get; set; }

    public DateTime? Qpggeneratedon { get; set; }

    public int? Qpgdownloadedbyusrsysid { get; set; }

    public DateTime? Qpgdownloadedon { get; set; }

    public int? Qpgnoofcandidates { get; set; }

    public string? Qpghqprefnum { get; set; }

    public DateTime? Qpgscheduleon { get; set; }
}

using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Uploadtestresult
{
    public long Utrsysid { get; set; }

    public int Utrhtbtlsysid { get; set; }

    public DateTime Utrhtbdate { get; set; }

    public string Utrhtbtimeslot { get; set; } = null!;

    public int Utrhtbdlcsysid { get; set; }

    public string? Utrstssvcode { get; set; }

    public int? Utruploadedusrsysid { get; set; }

    public DateTime? Utruploadedon { get; set; }

    public int? Utrnoofcandidates { get; set; }

    public string? Utrhqprefnum { get; set; }
}

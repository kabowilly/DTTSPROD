using System;
using System.Collections.Generic;

namespace DttsDataLayer.HQOra;

public partial class DttsResultview1
{
    public long Hqpsysid { get; set; }

    public DateTime Htbdate { get; set; }

    public string Cndid { get; set; } = null!;

    public string? Hqpresult { get; set; }

    public string? Cndname { get; set; }
}

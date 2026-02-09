using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Logdtl
{
    public int Lognum { get; set; }

    public DateTime Logdate { get; set; }

    public decimal Logusrsysid { get; set; }

    public string Logdesc { get; set; } = null!;

    public virtual User Logusrsys { get; set; } = null!;
}

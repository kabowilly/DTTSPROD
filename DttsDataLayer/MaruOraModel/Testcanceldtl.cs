using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Testcanceldtl
{
    public long Tcdsysid { get; set; }

    public int Tcdhtbsysid { get; set; }

    public decimal Tcdcancelledbyusrsysid { get; set; }

    public DateTime Tcdcancelledon { get; set; }

    public string Tcdreasons { get; set; } = null!;

    public virtual User Tcdcancelledbyusrsys { get; set; } = null!;

    public virtual Hqtestbooking Tcdhtbsys { get; set; } = null!;
}

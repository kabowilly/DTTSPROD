using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Hqlogonslip
{
    public long Hqlsysid { get; set; }

    public long Hqlhqpsysid { get; set; }

    public string? Hqlpassword { get; set; }

    public decimal Hqgeneratedbyusrsysid { get; set; }

    public DateTime Hqgeneratedon { get; set; }

    public virtual User Hqgeneratedbyusrsys { get; set; } = null!;

    public virtual Hqquestionpaper Hqlhqpsys { get; set; } = null!;
}

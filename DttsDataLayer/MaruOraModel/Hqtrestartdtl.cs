using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Hqtrestartdtl
{
    public int Hqtrsysid { get; set; }

    public long Hqtrhqpsysid { get; set; }

    public decimal Hqtrestartbyusrsysid { get; set; }

    public DateTime Hqtrestarton { get; set; }

    public string Hqtrreasons { get; set; } = null!;

    public virtual User Hqtrestartbyusrsys { get; set; } = null!;

    public virtual Hqquestionpaper Hqtrhqpsys { get; set; } = null!;
}

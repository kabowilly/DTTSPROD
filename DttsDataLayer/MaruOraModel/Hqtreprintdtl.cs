using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Hqtreprintdtl
{
    public int Hqtrsysid { get; set; }

    public long Hqtrhqpsysid { get; set; }

    public decimal Hqtreprintbyusrsysid { get; set; }

    public DateTime Hqtrreprinton { get; set; }

    public string Hqtrreasons { get; set; } = null!;

    public virtual User Hqtreprintbyusrsys { get; set; } = null!;

    public virtual Hqquestionpaper Hqtrhqpsys { get; set; } = null!;
}

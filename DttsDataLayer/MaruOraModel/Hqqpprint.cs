using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Hqqpprint
{
    public int Hqppsysid { get; set; }

    public long Hqpphqpsysid { get; set; }

    public decimal Hqpprintedbyusrsysid { get; set; }

    public DateTime Hqpprintedon { get; set; }

    public virtual Hqquestionpaper Hqpphqpsys { get; set; } = null!;

    public virtual User Hqpprintedbyusrsys { get; set; } = null!;
}

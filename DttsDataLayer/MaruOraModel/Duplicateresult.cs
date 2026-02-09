using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Duplicateresult
{
    public int Dtrsysid { get; set; }

    public long Dtrhqpsysid { get; set; }

    public string Dtrreceiptno { get; set; } = null!;

    public DateTime Dtrreceiptdate { get; set; }

    public decimal Dtrissuedbyusrsysid { get; set; }

    public DateTime Dtrissuedon { get; set; }

    public virtual Hqquestionpaper Dtrhqpsys { get; set; } = null!;

    public virtual User Dtrissuedbyusrsys { get; set; } = null!;
}

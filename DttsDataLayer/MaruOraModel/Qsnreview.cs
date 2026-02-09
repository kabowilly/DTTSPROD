using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Qsnreview
{
    public long? Qrhqpsysid { get; set; }

    public decimal? Qrreviewreqdbyusrsysid { get; set; }

    public DateTime? Qrreviewreqdon { get; set; }

    public string? Qrreviewreasons { get; set; }

    public decimal? Qrreviewedbyusrsysid { get; set; }

    public DateTime? Qrreviewedon { get; set; }

    public string? Qrreviewstssvcode { get; set; }

    public string? Qrrevcnt { get; set; }

    public virtual Hqquestionpaper? Qrhqpsys { get; set; }

    public virtual User? Qrreviewedbyusrsys { get; set; }

    public virtual User? Qrreviewreqdbyusrsys { get; set; }
}

using System;
using System.Collections.Generic;

namespace DttsDataLayer.HQOra;

public partial class Question
{
    public decimal Qsnsysid { get; set; }

    public decimal Qsnstpsysid { get; set; }

    public string Qsnfrqid { get; set; } = null!;

    public string Qsnengdesc { get; set; } = null!;

    public string Qsnsetdesc { get; set; } = null!;

    public string Qsnstssvcode { get; set; } = null!;

    public decimal Qsncreatedbyusrsysid { get; set; }

    public DateTime Qsncreatedon { get; set; }

    public decimal? Qsnmodifiedbyusrsysid { get; set; }

    public DateTime? Qsnmodifiedon { get; set; }

    public decimal? Qsnapprovedbyusrsysid { get; set; }

    public DateTime? Qsnapprovedon { get; set; }

    public decimal? Qsnobsoletebyusrsysid { get; set; }

    public DateTime? Qsnobsoleteon { get; set; }

    public string? Qsnobsoletereason { get; set; }

    public byte[]? Qsnimage { get; set; }

    public DateTime? Qsnlastseldate { get; set; }

    public long? Qsnnooftimes { get; set; }

    public string? Hqpqimagename { get; set; }

    public string? ImgFlag { get; set; }

    public virtual User? Qsnapprovedbyusrsys { get; set; }

    public virtual User Qsncreatedbyusrsys { get; set; } = null!;

    public virtual Frequency Qsnfrq { get; set; } = null!;

    public virtual User? Qsnmodifiedbyusrsys { get; set; }

    public virtual User? Qsnobsoletebyusrsys { get; set; }

    public virtual Subtopic Qsnstpsys { get; set; } = null!;
}

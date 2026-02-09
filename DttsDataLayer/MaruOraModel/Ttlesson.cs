using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Ttlesson
{
    public decimal Ttlsysid { get; set; }

    public decimal Ttlttdlcsysid { get; set; }

    public decimal Ttllsnsysid { get; set; }

    public byte Minquestions { get; set; }

    public byte Maxquestions { get; set; }

    public decimal Ttlcreatedbyusrsysid { get; set; }

    public DateTime Ttlcreatedon { get; set; }

    public decimal? Ttlmodifiedbyusrsysid { get; set; }

    public DateTime? Ttlmodifiedon { get; set; }

    public virtual User Ttlcreatedbyusrsys { get; set; } = null!;

    public virtual Lesson Ttllsnsys { get; set; } = null!;

    public virtual User? Ttlmodifiedbyusrsys { get; set; }

    public virtual Testtemplate Ttlttdlcsys { get; set; } = null!;
}

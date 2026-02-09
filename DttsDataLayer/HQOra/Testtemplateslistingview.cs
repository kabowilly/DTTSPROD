using System;
using System.Collections.Generic;

namespace DttsDataLayer.HQOra;

public partial class Testtemplateslistingview
{
    public decimal Ttdlcsysid { get; set; }

    public string Dlccode { get; set; } = null!;

    public string Dlcdesc { get; set; } = null!;

    public byte Ttmaxquestion { get; set; }

    public byte Tttotmark { get; set; }

    public byte Ttpassmark { get; set; }

    public byte Ttmaxduration { get; set; }

    public byte Ttmaxlatetime { get; set; }

    public byte Ttmaxleavetime { get; set; }

    public decimal Ttllsnsysid { get; set; }

    public string Lsnid { get; set; } = null!;

    public string Lsndesc { get; set; } = null!;

    public byte Minquestions { get; set; }

    public byte Maxquestions { get; set; }

    public string Createdby { get; set; } = null!;

    public string? Modifiedby { get; set; }

    public string? Approvedby { get; set; }

    public string? Createdon { get; set; }

    public string? Modifiedon { get; set; }

    public string? Approvedon { get; set; }
}

using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Testtemplate
{
    public decimal Ttdlcsysid { get; set; }

    public byte Ttmaxquestion { get; set; }

    public byte Ttmaxduration { get; set; }

    public byte Ttmaxlatetime { get; set; }

    public byte Ttmaxleavetime { get; set; }

    public byte Tttotmark { get; set; }

    public byte Ttpassmark { get; set; }

    public string Ttstssvcode { get; set; } = null!;

    public decimal Ttcreatedbyusrsysid { get; set; }

    public DateTime Ttcreatedon { get; set; }

    public decimal? Ttmodifiedbyusrsysid { get; set; }

    public DateTime? Ttmodifiedon { get; set; }

    public decimal? Ttapprovedbyusrsysid { get; set; }

    public DateTime? Ttapprovedon { get; set; }

    public virtual ICollection<Ttlesson> Ttlessons { get; set; } = new List<Ttlesson>();
}

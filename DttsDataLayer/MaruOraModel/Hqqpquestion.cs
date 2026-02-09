using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Hqqpquestion
{
    public long Hqpqsysid { get; set; }

    public long? Hqpqqsnno { get; set; }

    public long Hqpqhqpsysid { get; set; }

    public long Hqpqqsnsysid { get; set; }

    public string Hqpqengdesc { get; set; } = null!;

    public string Hqpqsetdesc { get; set; } = null!;

    public byte[]? Hqpqimage { get; set; }

    public DateTime? Hqpqtimeanswrd { get; set; }

    public string? Hqpqreviewflag { get; set; }

    public decimal? Hqpqrandom { get; set; }

    public virtual ICollection<Hqqpanswer> Hqqpanswers { get; set; } = new List<Hqqpanswer>();
}

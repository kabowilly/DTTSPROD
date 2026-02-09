using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Hqqpanswer
{
    public long Hqpasysid { get; set; }

    public long Hqpahqpqsysid { get; set; }

    public long Hqpaanssysid { get; set; }

    public string Hqpaengdesc { get; set; } = null!;

    public string Hqpasetsdesc { get; set; } = null!;

    public string Hqpaiscorrect { get; set; } = null!;

    public string? Hqpaisselected { get; set; }

    public decimal? Hqparandom { get; set; }

    public virtual Hqqpquestion Hqpahqpqsys { get; set; } = null!;
}

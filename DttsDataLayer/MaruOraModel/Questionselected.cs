using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Questionselected
{
    public int Qssysid { get; set; }

    public int Qsqsnsysid { get; set; }

    public int Qsdlcsysid { get; set; }

    public DateTime Qstestdate { get; set; }

    public string Qstimeslot { get; set; } = null!;
}

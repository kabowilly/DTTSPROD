using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Qsnsimage
{
    public decimal Qsnsysid { get; set; }

    public byte[]? Qsnimage { get; set; }

    public DateTime? Qsnmodifiedon { get; set; }
}

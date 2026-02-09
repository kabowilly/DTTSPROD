using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Operation
{
    public int Oprsysid { get; set; }

    public string Oprname { get; set; } = null!;

    public string? Oprcreatedby { get; set; }

    public DateTime? Oprcreatedon { get; set; }

    public string? Oprmodifiedby { get; set; }

    public DateTime? Oprmodifiedon { get; set; }
}

using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Dlclass
{
    public decimal Dlcsysid { get; set; }

    public string Dlccode { get; set; } = null!;

    public string Dlcdesc { get; set; } = null!;

    public DateTime Dlccreatedon { get; set; }

    public DateTime? Dlcmodifiedon { get; set; }

    public int? Dlccreatedby { get; set; }

    public int? Dlcmodifiedby { get; set; }
}

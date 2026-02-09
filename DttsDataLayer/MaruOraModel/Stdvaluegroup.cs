using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Stdvaluegroup
{
    public string Svgcode { get; set; } = null!;

    public string Svgdesc { get; set; } = null!;

    public string? Svgcreatedby { get; set; }

    public DateTime? Svgcreatedon { get; set; }

    public string? Svgmodifiedby { get; set; }

    public DateTime? Svgmodifiedon { get; set; }
}

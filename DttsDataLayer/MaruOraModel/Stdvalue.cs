using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Stdvalue
{
    public string Svcode { get; set; } = null!;

    public string Svsvgcode { get; set; } = null!;

    public string Svdesc { get; set; } = null!;

    public string? Svcreatedby { get; set; }

    public DateTime? Svcreatedon { get; set; }

    public string? Svmodifiedby { get; set; }

    public DateTime? Svmodifiedon { get; set; }
}

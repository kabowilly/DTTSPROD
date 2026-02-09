using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Nationality
{
    public int Ntysysid { get; set; }

    public string Ntycode { get; set; } = null!;

    public string Ntydesc { get; set; } = null!;

    public DateTime Ntycreatedon { get; set; }

    public DateTime? Ntymodifiedon { get; set; }

    public int? Ntycreatedby { get; set; }

    public int? Ntymodifiedby { get; set; }
}

using System;
using System.Collections.Generic;

namespace DttsDataLayer.HQOra;

public partial class Testlocation
{
    public int Tlsysid { get; set; }

    public string Tlcode { get; set; } = null!;

    public string Tlname { get; set; } = null!;

    public string Tlhastouchscreen { get; set; } = null!;

    public string? Tldblinkname { get; set; }

    public DateTime? Tlcreatedon { get; set; }

    public int? Tlcreatedby { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}

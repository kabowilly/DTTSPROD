using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Menuitem
{
    public int Mnuid { get; set; }

    public string Mnuname { get; set; } = null!;

    public int? Mnuparentmnuid { get; set; }

    public byte Mnudisplayorder { get; set; }

    public string Mnuenabled { get; set; } = null!;

    public string? Mnuurl { get; set; }

    public string? Mnuhelppage { get; set; }

    public string? Mnucreatedby { get; set; }

    public DateTime? Mnucreatedon { get; set; }

    public string? Mnumodifiedby { get; set; }

    public DateTime? Mnumodifiedon { get; set; }

    public virtual ICollection<Systemaccessright> Systemaccessrights { get; set; } = new List<Systemaccessright>();
}

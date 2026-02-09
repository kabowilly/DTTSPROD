using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Systemaccessright
{
    public int Sarsysid { get; set; }

    public int Sarmnuid { get; set; }

    public int Sarrlesysid { get; set; }

    public string? Sarcanadd { get; set; }

    public string? Sarcanedit { get; set; }

    public string? Sarcandelete { get; set; }

    public string? Sarcanobslte { get; set; }

    public string? Sarcanapprove { get; set; }

    public string? Sarcanenable { get; set; }

    public int Sarcreatedbyusrsysid { get; set; }

    public DateTime Sarcreatedon { get; set; }

    public int? Sarmodifiedbyusrsysid { get; set; }

    public DateTime? Sarmodifiedon { get; set; }

    public virtual Menuitem Sarmnu { get; set; } = null!;

    public virtual Role Sarrlesys { get; set; } = null!;
}

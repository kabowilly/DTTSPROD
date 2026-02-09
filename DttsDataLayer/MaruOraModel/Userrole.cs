using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Userrole
{
    public int Ursysid { get; set; }

    public decimal Urusrsysid { get; set; }

    public int Urrlesysid { get; set; }

    public int Urcreatedbyusrsysid { get; set; }

    public DateTime Urcreatedon { get; set; }

    public int? Urmodifiedbyusrsysid { get; set; }

    public DateTime? Urmodifiedon { get; set; }

    public virtual Role Urrlesys { get; set; } = null!;

    public virtual User Urusrsys { get; set; } = null!;
}

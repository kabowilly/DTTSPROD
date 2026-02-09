using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Systemparameter
{
    public string Spid { get; set; } = null!;

    public string Spdesc { get; set; } = null!;

    public string Sptype { get; set; } = null!;

    public string Spvalue { get; set; } = null!;

    public int Spcreatedbyusrsysid { get; set; }

    public DateTime Spcreatedon { get; set; }

    public int? Spmodifiedbyusrsysid { get; set; }

    public DateTime? Spmodifiedon { get; set; }
}

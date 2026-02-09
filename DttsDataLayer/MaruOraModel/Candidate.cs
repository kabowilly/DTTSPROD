using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Candidate
{
    public long Cndsysid { get; set; }

    public string Cndid { get; set; } = null!;

    public string Cndidtype { get; set; } = null!;

    public string Cndisliterate { get; set; } = null!;

    public int Cndntysysid { get; set; }

    public string Cndsurname { get; set; } = null!;

    public string Cndfirstname { get; set; } = null!;

    public string Cndgender { get; set; } = null!;

    public DateTime Cndbirthdate { get; set; }

    public byte Cndage { get; set; }

    public DateTime Cndcreatedon { get; set; }

    public DateTime? Cndmodifiedon { get; set; }

    public int? Cndcreatedby { get; set; }

    public int? Cndmodifiedby { get; set; }

    public byte[]? Cndphoto { get; set; }
}

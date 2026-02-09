using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Hqtestbooking
{
    public int Htbsysid { get; set; }

    public int Htbtlsysid { get; set; }

    public DateTime Htbdate { get; set; }

    public string Htbtimeslot { get; set; } = null!;

    public int Htbdlcsysid { get; set; }

    public long Htbcndsysid { get; set; }

    public string? Htbstssvcode { get; set; }

    public DateTime? Htbcreatedon { get; set; }

    public DateTime? Htbmodifiedon { get; set; }

    public int? Htbcreatedby { get; set; }

    public int? Htbmodifiedby { get; set; }

    public string? Language { get; set; }

    public virtual ICollection<Hqquestionpaper> Hqquestionpapers { get; set; } = new List<Hqquestionpaper>();

    public virtual Testcanceldtl? Testcanceldtl { get; set; }
}

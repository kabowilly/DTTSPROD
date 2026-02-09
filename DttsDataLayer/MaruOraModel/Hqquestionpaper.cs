using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Hqquestionpaper
{
    public long Hqpsysid { get; set; }

    public int Hqphtbsysid { get; set; }

    public string Hqprefnum { get; set; } = null!;

    public byte Hqptotquestions { get; set; }

    public string? Hqpcndpresent { get; set; }

    public byte? Hqpcorrectans { get; set; }

    public byte? Hqpwrongans { get; set; }

    public byte Hqptestduration { get; set; }

    public DateTime? Hqpexamstarttime { get; set; }

    public DateTime? Hqpexamendtime { get; set; }

    public byte? Hqptimeleft { get; set; }

    public decimal? Hqpexaminerusrsysid { get; set; }

    public string? Hqpslctlanguage { get; set; }

    public string Hqpstssvcode { get; set; } = null!;

    public string? Hqpabadonreason { get; set; }

    public string? Hqpresultprinted { get; set; }

    public string? Hqpresult { get; set; }

    public string? Hqpresultserialno { get; set; }

    public string? Hqpcndloggedin { get; set; }

    public string? Hqpduplicateissued { get; set; }

    public virtual ICollection<Duplicateresult> Duplicateresults { get; set; } = new List<Duplicateresult>();

    public virtual ICollection<Hqlogonslip> Hqlogonslips { get; set; } = new List<Hqlogonslip>();

    public virtual User? Hqpexaminerusrsys { get; set; }

    public virtual Hqtestbooking Hqphtbsys { get; set; } = null!;

    public virtual ICollection<Hqqpprint> Hqqpprints { get; set; } = new List<Hqqpprint>();

    public virtual ICollection<Hqtreprintdtl> Hqtreprintdtls { get; set; } = new List<Hqtreprintdtl>();

    public virtual ICollection<Hqtrestartdtl> Hqtrestartdtls { get; set; } = new List<Hqtrestartdtl>();
}

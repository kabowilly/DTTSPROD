using System;
using System.Collections.Generic;

namespace DttsDataLayer.HQOra;

public partial class User
{
    public decimal Usrsysid { get; set; }

    public string Usrid { get; set; } = null!;

    public string Usrsurname { get; set; } = null!;

    public string Usrfirstname { get; set; } = null!;

    public string Usrpoid { get; set; } = null!;

    public int Usrtlsysid { get; set; }

    public string Usrpassword { get; set; } = null!;

    public string Usrstssvcode { get; set; } = null!;

    public int Usrcreatedbysysid { get; set; }

    public DateTime Usrcreatedon { get; set; }

    public int? Usrmodifiedbysysid { get; set; }

    public DateTime? Usrmodifiedon { get; set; }

    public string? Usraccesstl { get; set; }

    public string? Usrflg { get; set; }

    public virtual ICollection<Duplicateresult> Duplicateresults { get; set; } = new List<Duplicateresult>();

    public virtual ICollection<Hqlogonslip> Hqlogonslips { get; set; } = new List<Hqlogonslip>();

    public virtual ICollection<Hqqpprint> Hqqpprints { get; set; } = new List<Hqqpprint>();

    public virtual ICollection<Hqquestionpaper> Hqquestionpapers { get; set; } = new List<Hqquestionpaper>();

    public virtual ICollection<Hqtreprintdtl> Hqtreprintdtls { get; set; } = new List<Hqtreprintdtl>();

    public virtual ICollection<Hqtrestartdtl> Hqtrestartdtls { get; set; } = new List<Hqtrestartdtl>();

    public virtual ICollection<Lesson> LessonLsncreatedbyusrsys { get; set; } = new List<Lesson>();

    public virtual ICollection<Lesson> LessonLsnmodifiedbyusrsys { get; set; } = new List<Lesson>();

    public virtual ICollection<Logdtl> Logdtls { get; set; } = new List<Logdtl>();

    public virtual ICollection<Question> QuestionQsnapprovedbyusrsys { get; set; } = new List<Question>();

    public virtual ICollection<Question> QuestionQsncreatedbyusrsys { get; set; } = new List<Question>();

    public virtual ICollection<Question> QuestionQsnmodifiedbyusrsys { get; set; } = new List<Question>();

    public virtual ICollection<Question> QuestionQsnobsoletebyusrsys { get; set; } = new List<Question>();

    public virtual ICollection<Role> RoleRlecreatedbyusrsys { get; set; } = new List<Role>();

    public virtual ICollection<Role> RoleRlemodifiedbyusrsys { get; set; } = new List<Role>();

    public virtual ICollection<Systemaccessright> SystemaccessrightSarcreatedbyusrsys { get; set; } = new List<Systemaccessright>();

    public virtual ICollection<Systemaccessright> SystemaccessrightSarmodifiedbyusrsys { get; set; } = new List<Systemaccessright>();

    public virtual ICollection<Testcanceldtl> Testcanceldtls { get; set; } = new List<Testcanceldtl>();

    public virtual ICollection<Ttlesson> TtlessonTtlcreatedbyusrsys { get; set; } = new List<Ttlesson>();

    public virtual ICollection<Ttlesson> TtlessonTtlmodifiedbyusrsys { get; set; } = new List<Ttlesson>();

    public virtual ICollection<Userrole> Userroles { get; set; } = new List<Userrole>();

    public virtual Testlocation Usrtlsys { get; set; } = null!;
}

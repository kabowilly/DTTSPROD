using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Subtopic
{
    public decimal Stpsysid { get; set; }

    public decimal Stplsnsysid { get; set; }

    public string Stpid { get; set; } = null!;

    public string Stpdesc { get; set; } = null!;

    public string Stpstssvcode { get; set; } = null!;

    public decimal Stpcreatedbyusrsysid { get; set; }

    public DateTime Stpcreatedon { get; set; }

    public decimal? Stpmodifiedbyusrsysid { get; set; }

    public DateTime? Stpmodifiedon { get; set; }

    public string? Stpobsorsn { get; set; }

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    public virtual Lesson Stplsnsys { get; set; } = null!;
}

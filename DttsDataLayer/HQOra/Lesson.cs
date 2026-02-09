using System;
using System.Collections.Generic;

namespace DttsDataLayer.HQOra;

public partial class Lesson
{
    public decimal Lsnsysid { get; set; }

    public string Lsnid { get; set; } = null!;

    public string Lsndesc { get; set; } = null!;

    public string Lsnstssvcode { get; set; } = null!;

    public decimal Lsncreatedbyusrsysid { get; set; }

    public DateTime Lsncreatedon { get; set; }

    public decimal? Lsnmodifiedbyusrsysid { get; set; }

    public DateTime? Lsnmodifiedon { get; set; }

    public string? Lsnobsorsn { get; set; }

    public string? Lsndelflg { get; set; }

    public virtual User Lsncreatedbyusrsys { get; set; } = null!;

    public virtual User? Lsnmodifiedbyusrsys { get; set; }

    public virtual ICollection<Subtopic> Subtopics { get; set; } = new List<Subtopic>();

    public virtual ICollection<Ttlesson> Ttlessons { get; set; } = new List<Ttlesson>();
}

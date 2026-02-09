using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Vprintquestionpaper
{
    public DateTime Htbdate { get; set; }

    public decimal? Nocnd { get; set; }

    public decimal? Literate { get; set; }

    public decimal? Illiterate { get; set; }

    public decimal? Englishqps { get; set; }

    public decimal? Setswanaqps { get; set; }

    public string? Dlccode { get; set; }

    public string? Hqprefnum { get; set; }

    public string? Svcode { get; set; }

    public string Htbtimeslot { get; set; } = null!;

    public long? Hqpsysid { get; set; }

    public int Tlsysid { get; set; }

    public string? Hqpstssvcode { get; set; }
}

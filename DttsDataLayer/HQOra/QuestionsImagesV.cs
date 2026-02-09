using System;
using System.Collections.Generic;

namespace DttsDataLayer.HQOra;

public partial class QuestionsImagesV
{
    public decimal Qsnsysid { get; set; }

    public byte[]? Qsnimage { get; set; }

    public string? ImgFlag { get; set; }

    public DateTime? Qsnmodifiedon { get; set; }
}

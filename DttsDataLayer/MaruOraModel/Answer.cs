using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Answer
{
    public long Anssysid { get; set; }

    public int Ansqsnsysid { get; set; }

    public string Ansengdesc { get; set; } = null!;

    public string Anssetsdesc { get; set; } = null!;

    public string Ansiscorrect { get; set; } = null!;
}

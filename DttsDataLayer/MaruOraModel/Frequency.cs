using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Frequency
{
    public string Frqid { get; set; } = null!;

    public string Frqdesc { get; set; } = null!;

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
}

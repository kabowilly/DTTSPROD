using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class Jobsscheduled
{
    public long Jssysid { get; set; }

    public long Jsid { get; set; }

    public long? Jstlsysid { get; set; }

    public DateTime? Jsdate { get; set; }

    public long? Jsusrsysid { get; set; }

    public string? Jsstssvcode { get; set; }

    public long? Jscreatedbyusrsysid { get; set; }

    public DateTime? Jscreatedon { get; set; }

    public long? Jsoraid { get; set; }
}

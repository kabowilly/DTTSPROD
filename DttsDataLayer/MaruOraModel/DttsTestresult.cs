using System;
using System.Collections.Generic;

namespace DttsDataLayer.MaruOraModel;

public partial class DttsTestresult
{
    public long Dtrsysid { get; set; }

    public long? Dtrlocation { get; set; }

    public DateTime? DtrexamDate { get; set; }

    public string? Dtrtimeslot { get; set; }

    public long? Dtrclasssysid { get; set; }

    public long? Dtrcandidatesysid { get; set; }

    public short? Dtrtotalquestions { get; set; }

    public short? Dtrcorrectanswers { get; set; }

    public short? Dtrpassmark { get; set; }

    public string? Dtrresult { get; set; }

    public string? Dtrtheorytestresultrefno { get; set; }

    public string? Dtrstatus { get; set; }

    public long? Dtrexaminerid { get; set; }

    public long? Dtrinsertedby { get; set; }

    public DateTime? Dtrinsertedon { get; set; }

    public long? Dtrprocessedby { get; set; }

    public DateTime? Dtrprocessedon { get; set; }

    public string? Dtrerrordescription { get; set; }
}

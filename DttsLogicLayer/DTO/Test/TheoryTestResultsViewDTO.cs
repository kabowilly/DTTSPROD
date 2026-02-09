using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DttsLogicLayer.DTO.Test
{
    public partial class TheoryTestResultsViewDTO
    {
        public long Hqpsysid { get; set; }

        public int Hqphtbsysid { get; set; }

        public int Htbdlcsysid { get; set; }

        public string Htbdate2 { get; set; } = null!;

        public DateTime Htbdate { get; set; }

        public string Htbtimeslot { get; set; } = null!;

        public int Htbtlsysid { get; set; }

        public long Htbcndsysid { get; set; }

        public string Cndid { get; set; } = null!;

        public string? Cndname { get; set; }

        public string? Gender { get; set; }

        public DateTime Cndbirthdate { get; set; }

        public string? Examinername { get; set; }

        public string? Usrpoid { get; set; }

        public string? Dlcdesc { get; set; }

        public string? Tlcode { get; set; }

        public string? Tlname { get; set; }

        public byte Cndage { get; set; }

        public byte? Hqpcorrectans { get; set; }

        public byte? Hqpwrongans { get; set; }

        public byte Hqptotquestions { get; set; }

        public byte? Ttpassmark { get; set; }

        public string? Hqpresult { get; set; }

        public string? Hqpresultserialno { get; set; }

        public string? Ntydesc { get; set; }

        public string? Hqpcndpresent { get; set; }

        public string? Dlccode { get; set; }

        public string Hqpstssvcode { get; set; } = null!;

        public int? Tlsysid { get; set; }

        public long Cndsysid { get; set; }

        public string? Hqpduplicateissued { get; set; }

        public decimal? Hqpexaminerusrsysid { get; set; }
    }

}

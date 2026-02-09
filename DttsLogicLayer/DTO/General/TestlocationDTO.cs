using DttsDataLayer.Collection.GetLocations;
using DttsDataLayer.MaruOraModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DttsLogicLayer.DTO.General
{
    public class TestlocationDTO
    {
        public int Tlsysid { get; set; }

        public string Tlcode { get; set; } = null!;

        public string Tlname { get; set; } = null!;

        public string Tlhastouchscreen { get; set; } = null!;

        public string? Tldblinkname { get; set; }

        public DateTime? Tlcreatedon { get; set; }

        public int? Tlcreatedby { get; set; }

        public List<TestlocationDTO> TestlocationList { get; set; } = new();

    }
}

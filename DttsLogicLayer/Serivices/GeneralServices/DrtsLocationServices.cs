using DttsDataLayer.Collection.GetLocations;
using DttsDataLayer.MaruOraModel;
using DttsLogicLayer.DTO.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DttsLogicLayer.Serivices.GeneralServices
{
    public class DrtsLocationServices
    {
        public List<TestlocationDTO> getDrtsLocations()
        {
            DrtsLocationDl drtsLocations = new DrtsLocationDl();

            var loc = drtsLocations.GetLocations();

            return loc.Select(x => new TestlocationDTO
            {
                Tlsysid = x.Tlsysid,
                Tlcode = x.Tlcode,
                Tlname = x.Tlname,
                Tlhastouchscreen = x.Tlhastouchscreen,
                Tldblinkname = x.Tldblinkname,
                Tlcreatedon = x.Tlcreatedon,
                Tlcreatedby = x.Tlcreatedby
            }).ToList();
        }

    }
}

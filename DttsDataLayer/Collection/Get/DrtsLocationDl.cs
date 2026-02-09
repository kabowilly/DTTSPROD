using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DttsDataLayer.MaruOraModel;

namespace DttsDataLayer.Collection.GetLocations
{
    public class DrtsLocationDl
    {
        public DrtsLocationDl() { 
        }

        public List<Testlocation> GetLocations() {
            using (DbContextMaruapula Db = new DbContextMaruapula())
            {
                var locations = Db.Testlocations.ToList();
                return locations;
            }       
        }
    }
}

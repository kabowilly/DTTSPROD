using DttsDataLayer.MaruOraModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DttsDataLayer.Collection.Get
{
    public class TheoryTestResultsViewDL
    {

        public List<Theorytestresultsview> GetTheoryTestResults()
        {
            using (DbContextMaruapula Db = new DbContextMaruapula())
            {
                var Results = Db.Theorytestresultsviews.ToList();
                return Results;
            }
        }
    }
}

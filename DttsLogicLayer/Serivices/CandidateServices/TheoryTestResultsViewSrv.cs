using DttsDataLayer.Collection.Get;
using DttsDataLayer.Collection.GetLocations;
using DttsLogicLayer.DTO.Test;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DttsLogicLayer.Serivices.CandidateServices
{
    public  class TheoryTestResultsViewSrv
    {
        public List<TheoryTestResultsViewDTO> GetTheoryTestResults()
        {
            TheoryTestResultsViewDL TheoryTestResults = new TheoryTestResultsViewDL();

            var test = TheoryTestResults.GetTheoryTestResults();

            return test.Select(x => new TheoryTestResultsViewDTO
            {
                Tlsysid = x.Tlsysid,
                Tlcode = x.Tlcode,
                Tlname = x.Tlname,
                Cndname = x.Cndname,
                Examinername = x.Examinername,
                Htbdate2 = x.Htbdate.ToString("dd-MMM-yy"),
                Htbtimeslot=x.Htbtimeslot,
                Dlccode=x.Dlccode,
                Ntydesc = x.Ntydesc
               
            }).ToList();
        }

    }
}

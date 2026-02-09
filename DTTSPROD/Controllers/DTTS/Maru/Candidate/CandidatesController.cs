using DttsLogicLayer.Serivices.CandidateServices;
using DttsLogicLayer.Serivices.GeneralServices;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Dynamic.Core;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace DTTSPROD.Controllers.DTTS.Maru.Candidate
{
    public class CandidatesController : Controller
    {
        public IActionResult TheoryTestResults()
        {
            return View();
        }




        [HttpPost]
        [IgnoreAntiforgeryToken]
        public IActionResult LoadTheorytestresultsData(DateTime TxtTestDOB, DateTime TxtTestDOB2)
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            string search = Request.Form["search[value]"].FirstOrDefault();
            var sortColumnIndex = Request.Form["order[0][column]"].FirstOrDefault();
            var sortColumn = Request.Form[$"columns[{sortColumnIndex}][name]"].FirstOrDefault();
            var sortColumnDir = Request.Form["order[0][dir]"].FirstOrDefault();
            int pageSize = string.IsNullOrEmpty(length) ? 10 : Convert.ToInt32(length);
            int skip = string.IsNullOrEmpty(start) ? 0 : Convert.ToInt32(start);
            TheoryTestResultsViewSrv getTheoryTestResults = new TheoryTestResultsViewSrv();
            var test = getTheoryTestResults.GetTheoryTestResults();

   
            DateTime? startDt = null;
            DateTime? endDt = null;

            if (TxtTestDOB != DateTime.MinValue && TxtTestDOB2 != DateTime.MinValue)
            {
                test = getTheoryTestResults.GetTheoryTestResults().Where(x => x.Htbdate >= TxtTestDOB).Where(x=>x.Htbdate <= TxtTestDOB2).ToList();
             
            }
            else
            {
                var testData = getTheoryTestResults.GetTheoryTestResults().ToList();

            }

            var data = test.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                data = data.Where(x => x.Tlname.Contains(search) || x.Tlcode.Contains(search));
            }
            int total = data.Count();
            if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDir))
            {
                data = data.OrderBy($"{sortColumn} {sortColumnDir}");
            }
            var result = data.Skip(skip).Take(pageSize).ToList();
            return Json(new
            {
                draw = draw,
                recordsFiltered = total,
                recordsTotal = total,
                data = result
            });
        }








    }
}

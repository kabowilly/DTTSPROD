using DttsLogicLayer;
using DttsLogicLayer.DTO.General;
using DttsLogicLayer.Serivices.GeneralServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace DTTSPROD.Controllers.DTTS.Maru
{
    public class CandidateController : Controller
    {
        // GET: CandidateController
        #region Default Code
        public ActionResult Index()
        {
            TestlocationDTO getDRTSLocation = new TestlocationDTO();
            //var stations = getDRTSLocation.getDrtsLocations();
            return View();
        }

        // GET: CandidateController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: CandidateController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CandidateController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: CandidateController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: CandidateController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: CandidateController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: CandidateController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        #endregion Default Code
        #region Locations

        //public IActionResult Locations()
        //{
        //    DrtsLocationServices getDRTSLocation = new DrtsLocationServices();
        //    var stations = getDRTSLocation.getDrtsLocations();
        //    TestlocationDTO model = new TestlocationDTO();
        //    model.TestlocationList = stations;
        //    return View(model);

        //}

        public IActionResult Locations()
        {
            DrtsLocationServices getDRTSLocation = new DrtsLocationServices();
            var stations = getDRTSLocation.getDrtsLocations();

            var model = new TestlocationDTO
            {
                TestlocationList = stations
            };

            return View(model);
        }


        //[HttpPost]
        //public IActionResult LoadTestLocationsData()
        //{
        //    var draw = Request.Form["draw"].FirstOrDefault();
        //    var start = Request.Form["start"].FirstOrDefault();
        //    var length = Request.Form["length"].FirstOrDefault();
        //    string search = Request.Form["search[value]"].FirstOrDefault();
        //    var sortColumnIndex = Request.Form["order[0][column]"].FirstOrDefault();
        //    var sortColumn = Request.Form[$"columns[{sortColumnIndex}][name]"].FirstOrDefault();
        //    var sortColumnDir = Request.Form["order[0][dir]"].FirstOrDefault();
        //    int pageSize = string.IsNullOrEmpty(length) ? 0 : Convert.ToInt32(length);
        //    int skip = string.IsNullOrEmpty(start) ? 0 : Convert.ToInt32(start);
        //    int totalRecords = 0;
        //    //OracleDbContext db = new OracleDbContext()

        //    DrtsLocationServices getDRTSLocation = new DrtsLocationServices();
        //    var stations = getDRTSLocation.getDrtsLocations();

        //        var v = stations.OrderBy(x => x.Tlcode).Distinct();
        //        // Sorting
        //        if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDir))
        //        {
        //        //v = v.OrderBy($"{sortColumn} {sortColumnDir}");
        //        v = v.AsQueryable().OrderBy($"{sortColumn} {sortColumnDir}");
        //        }
        //        // Filtering (Search)
        //        if (!string.IsNullOrEmpty(search))
        //        {
        //            v = v.Where(p =>
        //                p.Tlsysid.ToString().ToLower().Contains(search.ToLower()) ||
        //                p.Tlcode.ToLower().Contains(search.ToLower()) ||
        //                p.Tlname.ToString().Contains(search));
        //        }
        //        totalRecords = v.Count();
        //        var data = v.Skip(skip).Take(pageSize).OrderByDescending(x => x.Tlname).ToList();
        //        return Json(new { draw, recordsFiltered = totalRecords, recordsTotal = totalRecords, data });           
        //}

        [HttpPost]
        public IActionResult LoadTestLocationsData()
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

            // Load your data here
            DrtsLocationServices getDRTSLocation = new DrtsLocationServices();
            var stations = getDRTSLocation.getDrtsLocations();

            var data = stations.AsQueryable();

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


        #endregion Locations

    }
}

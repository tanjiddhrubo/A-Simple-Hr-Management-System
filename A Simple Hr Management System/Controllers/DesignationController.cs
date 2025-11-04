using A_Simple_Hr_Management_System.Interfaces;
using A_Simple_Hr_Management_System.Models; // Assuming Designation.cs is here
using Microsoft.AspNetCore.Mvc;

namespace A_Simple_Hr_Management_System.Controllers
{
    public class DesignationController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public DesignationController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Helper method to read the cookie
        private Guid? GetSelectedCompanyId()
        {
            var cookie = Request.Cookies["SelectedCompanyId"];
            if (Guid.TryParse(cookie, out Guid companyId))
                return companyId;
            return null;
        }

        // MODIFIED: Index() now only returns the view shell
        public IActionResult Index()
        {
            var companyId = GetSelectedCompanyId();
            if (companyId.HasValue)
            {
                ViewBag.SelectedCompanyName = _unitOfWork.Companies.Get(c => c.ComId == companyId)?.ComName;
            }
            return View(); // Returns the empty view
        }

        // ADDED: New action to load data as JSON
        [HttpGet]
        public IActionResult LoadDesignations()
        {
            try
            {
                var companyId = GetSelectedCompanyId();
                if (companyId == null)
                {
                    return Json(new List<Designation>());
                }

                
                var designations = _unitOfWork.Designations.GetAll(d => d.ComId == companyId).ToList();

                return Json(designations); // Return as a simple JSON array
            }
            catch (Exception ex)
            {
                // Added try...catch for safety
                return StatusCode(500, new { message = "An error occurred while loading data." });
            }
        }


        // GET: /Designation/Create
        public IActionResult Create()
        {
            var selectedCompanyIdCookie = Request.Cookies["SelectedCompanyId"];
            if (!Guid.TryParse(selectedCompanyIdCookie, out Guid companyId))
            {
                return RedirectToAction(nameof(Index));
            }

            var designation = new Designation { ComId = companyId };
            return PartialView("_Create", designation);
        }

        // POST: /Designation/CreateAjax
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateAjax(Designation designation)
        {
            if (ModelState.IsValid)
            {
                designation.DesigId = Guid.NewGuid(); // Assuming DesigId
                _unitOfWork.Designations.Add(designation);
                _unitOfWork.Save();
                return Ok(new { success = true });
            }
            return BadRequest(new { success = false, message = "Validation Error." });
        }

        // GET: /Designation/Edit/5
        public IActionResult Edit(Guid id)
        {
            var designation = _unitOfWork.Designations.Get(d => d.DesigId == id);
            if (designation == null)
            {
                return NotFound();
            }
            return PartialView("_Edit", designation);
        }

        // POST: /Designation/EditAjax
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditAjax(Designation designation)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.Designations.Update(designation);
                _unitOfWork.Save();
                return Ok(new { success = true });
            }
            return BadRequest(new { success = false, message = "Validation Error" });
        }

        // POST: /Designation/DeleteAjax/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteAjax(Guid id)
        {
            var designation = _unitOfWork.Designations.Get(d => d.DesigId == id);
            if (designation == null)
            {
                return BadRequest(new { success = false, message = "Error: Not Found" });
            }

            _unitOfWork.Designations.Remove(designation);
            _unitOfWork.Save();
            return Ok(new { success = true, message = "Delete successful." });
        }
    }
}
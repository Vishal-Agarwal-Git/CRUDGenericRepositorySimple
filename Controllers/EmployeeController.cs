using CRUDGenericRepositorySimple.Models;
using CRUDGenericRepositorySimple.Repository;
using Microsoft.AspNetCore.Mvc;

namespace CRUDGenericRepositorySimple.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IGenericRepository<tblEmployee> genericRepository;

        public EmployeeController(IGenericRepository<tblEmployee> genericRepository)
        {
            this.genericRepository = genericRepository;
        }
        public async Task<IActionResult> Index()
        {
            IEnumerable<tblEmployee> employees = await genericRepository.GetAllAsync();
            return View(employees);
        }

        public async Task<IActionResult> AddEmployee()
        {
            return View(new tblEmployee());
        }
        [HttpPost]
        public async Task<IActionResult> AddEmployee(tblEmployee model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (model.Id == 0)
                    {
                        await genericRepository.AddAsync(model);
                        TempData["success"] = "Employee Added Successfully.";
                    }
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    TempData["error"] = model.Id == 0 ? "Error occurred while adding employee." : "Error occurred while updating employee.";
                    return View(model);
                }
            }
            return View(model);
        }

        public async Task<IActionResult> UpdateEmployee(int? id)
        {
            if (id == null)
            {
                return View(new tblEmployee());
            }
            else
            {
                tblEmployee employee = await genericRepository.GetByIdAsync(id.Value);
                if (employee == null)
                {
                    return NotFound();
                }
                else
                {
                    return View(employee);
                }
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateEmployee(tblEmployee model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await genericRepository.UpdateAsync(model);
                    TempData["success"] = "Employee Updated Successfully.";
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    TempData["error"] = model.Id == 0 ? "Error occurred while adding employee." : "Error occurred while updating employee.";
                    return View(model);
                }
            }
            return View(model);
        }

        public async Task<IActionResult> DeleteEmployee(int? id)
        {
            if (id == null)
            {
                return View(new tblEmployee());
            }
            else
            {
                tblEmployee employee = await genericRepository.GetByIdAsync(id.Value);
                if (employee == null)
                {
                    return NotFound();
                }
                else
                {
                    return View(employee);
                }
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                bool isDeleted = await genericRepository.RemoveAsync(id);
                if (isDeleted)
                {
                    TempData["success"] = "Record deleted successfully.";
                }
                else
                {
                    TempData["error"] = "Record not deleted?";
                }
            }
            catch (Exception)
            {
                throw;
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> EmployeeDetails(int? id)
        {

            tblEmployee employee = await genericRepository.GetByIdAsync(id.Value);
            if (employee == null)
            {
                return NotFound();
            }
            else
            {
                return View(employee);
            }
        }
    }
}

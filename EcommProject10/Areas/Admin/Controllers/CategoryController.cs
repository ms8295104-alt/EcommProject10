using EcommProject1.DataAccess.Repository.IRepository;
using EcommProject1.Models;
using Microsoft.AspNetCore.Mvc;

namespace EcommProject10.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
        
    {
        private readonly IUnitOfWork _unitOfWork;
        public CategoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            return View();
        }
        #region APIs
        public IActionResult GetAll()
        {
            var categoryList = _unitOfWork.Category.GetAll();
            return Json(new { data = _unitOfWork.Category.GetAll() });
        }
        public IActionResult Delete(int id)
        {
            var CategoryInDb = _unitOfWork.Category.Get(id);
            if (CategoryInDb == null)
                return Json(new { success = false, message = "Something went wrong" });
            _unitOfWork.Category.Remove(CategoryInDb);
            _unitOfWork.save();
            return Json(new { success = true, message = "Data deleted successfully" });
        }
        #endregion
        public IActionResult Upsert(int? id)
        {
            Category category = new Category();
            if (id == null) return View(category);
            category = _unitOfWork.Category.Get(id.GetValueOrDefault());
            if (category == null) return NotFound();
            return View(category);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Category category)
        {
            if(category == null)return NotFound();
            if(!ModelState.IsValid)return View(category);
            if(category.Id==0) 
                _unitOfWork.Category.Add(category);
            else
                _unitOfWork.Category.Update(category);
            _unitOfWork.save();
            return RedirectToAction(nameof(Index));
        }
    }
}


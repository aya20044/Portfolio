using Microsoft.AspNetCore.Mvc;
using Core.Entities;
using Web.ViewModels;
using Core.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore.Migrations;
namespace Web.Controllers
{
    public class PortfolioItemsController : Controller
    {
        private readonly IUnitOfWork<PortfolioItem> _portfolio;
        private readonly IWebHostEnvironment _hosting;
        public PortfolioItemsController(IUnitOfWork<PortfolioItem> portfolio, IWebHostEnvironment hosting)
        {
            _portfolio = portfolio;
            _hosting = hosting;
        }

        // GET: PortfolioItems
        public IActionResult Index()
        {
            return View(_portfolio.Entity.GetAll());
        }

        // GET: PortfolioItems/Details/5
        public IActionResult Details(Guid id)
        {
             var item = _portfolio.Entity.GetById(id);
              
            if (item == null)
            {
                return NotFound();
            }
            return View(item);
        }

        // GET: PortfolioItems/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PortfolioItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PortfolioViewModel model)
        {
            if (ModelState.IsValid)
            {
                if(model.File != null)
                {
                    string uploads = Path.Combine(_hosting.WebRootPath,@"img\portfolio");
                    string fullPath = Path.Combine(uploads, model.File.FileName);
                    model.File.CopyTo(new FileStream(fullPath, FileMode.Create));
                }
                // for repository 
                PortfolioItem item = new PortfolioItem()
                {
                    Name = model.Name,
                    Description = model.Description,
                    ImageUrl = model.File.FileName
                };
                _portfolio.Entity.Insert(item);
                _portfolio.Save();
                return RedirectToAction("Index");

            }
            // when there are errors return the user model displayed 
            return View(model);
        }

        // GET: PortfolioItems/Edit/5
        public IActionResult Edit(Guid id)
        {
            var item = _portfolio.Entity.GetById(id);
            PortfolioViewModel model = new PortfolioViewModel()
            {
                Name = item.Name,
                Description = item.Description,
                Id = item.Id,
                ImageUrl = item.ImageUrl
            };
            if (item == null)
            {
                return NotFound();
            }

            return View(model);
        }

        // POST: PortfolioItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, PortfolioViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.File != null)
                {
                    string uploads = Path.Combine(_hosting.WebRootPath, @"img\portfolio");
                    string fullPath = Path.Combine(uploads, model.File.FileName);
                    model.File.CopyTo(new FileStream(fullPath, FileMode.Create));
                }
                // for repository 
                PortfolioItem item = new PortfolioItem()
                {
                    Name = model.Name,
                    Description = model.Description,
                    ImageUrl = model.File.FileName,
                    Id = model.Id
                };
                _portfolio.Entity.Update(item);
                _portfolio.Save();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // GET: PortfolioItems/Delete/5
        public IActionResult Delete(Guid id)
        {
            var item = _portfolio.Entity.GetById(id);
            return View(item);
        }

        // POST: PortfolioItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            _portfolio.Entity.Delete(id);
            _portfolio.Save();
            return RedirectToAction("Index");
        }

        
    }
}

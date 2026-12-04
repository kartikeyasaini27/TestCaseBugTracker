using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestCaseBugTracker.Models;

namespace TestCaseBugTracker.Controllers
{
    public class TestCaseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TestCaseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TestCase
        public async Task<IActionResult> Index(string? searchString, string? statusFilter)
        {
            var query = _context.TestCases.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var term = searchString.Trim().ToLower();
                query = query.Where(t =>
                    (t.Title != null && t.Title.ToLower().Contains(term)) ||
                    (t.Description != null && t.Description.ToLower().Contains(term)) ||
                    (t.ExpectedResult != null && t.ExpectedResult.ToLower().Contains(term)));
            }

            if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "All")
            {
                query = query.Where(t => t.Status == statusFilter);
            }

            ViewBag.SearchString = searchString;
            ViewBag.StatusFilter = statusFilter ?? "All";

            var testcases = await query.ToListAsync();
            return View(testcases);
        }

        // GET: TestCase/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: TestCase/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TestCase testCase)
        {
            if (ModelState.IsValid)
            {
                _context.TestCases.Add(testCase);
                await _context.SaveChangesAsync();
                ViewBag.SuccessMessage = "Test Case saved to database successfully!";
                ModelState.Clear();
                return View();
            }
            return View(testCase);
        }

        // GET: TestCase/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var testCase = await _context.TestCases.FindAsync(id);
            if (testCase == null) return NotFound();

            return View(testCase);
        }

        // POST: TestCase/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TestCase testCase)
        {
            if (id != testCase.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(testCase);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(testCase);
        }

        // GET: TestCase/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var testCase = await _context.TestCases.FindAsync(id);
            if (testCase == null) return NotFound();

            return View(testCase);
        }

        // POST: TestCase/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var testCase = await _context.TestCases.FindAsync(id);
            if (testCase != null)
            {
                _context.TestCases.Remove(testCase);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
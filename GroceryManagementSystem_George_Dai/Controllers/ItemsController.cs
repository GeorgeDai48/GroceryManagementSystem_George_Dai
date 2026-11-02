
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GroceryManagementSystem_George_Dai.Models;
using GroceryManagementSystem_George_Dai.Data;

public class ItemsController : Controller
{
    private readonly ItemDbContext _context;

    public ItemsController(ItemDbContext context)
    {
        _context = context;
    }

    // GET: ITEMS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Items.ToListAsync());
    }

    // GET: ITEMS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var item = await _context.Items
            .FirstOrDefaultAsync(m => m.ItemId == id);
        if (item == null)
        {
            return NotFound();
        }

        return View(item);
    }

    // GET: ITEMS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ITEMS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ItemId,Name,Category,PurchaseDate,Quantity,Price")] Item item)
    {
        if (ModelState.IsValid)
        {
            _context.Add(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(item);
    }

    // GET: ITEMS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var item = await _context.Items.FindAsync(id);
        if (item == null)
        {
            return NotFound();
        }
        return View(item);
    }

    // POST: ITEMS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("ItemId,Name,Category,PurchaseDate,Quantity,Price")] Item item)
    {
        if (id != item.ItemId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(item);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ItemExists(item.ItemId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(item);
    }

    // GET: ITEMS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var item = await _context.Items
            .FirstOrDefaultAsync(m => m.ItemId == id);
        if (item == null)
        {
            return NotFound();
        }

        return View(item);
    }

    // POST: ITEMS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var item = await _context.Items.FindAsync(id);
        if (item != null)
        {
            _context.Items.Remove(item);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ItemExists(int? id)
    {
        return _context.Items.Any(e => e.ItemId == id);
    }

    // GET: ITEMS/Filter
    public async Task<IActionResult> Filter()
    {
        return View();
    }
    //POST: ITEMS/Filter
    [HttpPost]
    public async Task<IActionResult> Filter(ItemCategory? category)
    {

        return RedirectToAction("FilteredList", new{category});
    }

    // GET: ITEMS/FilteredList
    public async Task<IActionResult> FilteredList(ItemCategory? category)
    {
        var items = from i in _context.Items
                    select i;

        if (category != null)
        {
            items = items.Where(s => s.Category == category);
        }

        return View(await items.ToListAsync());
    }
    //GET: ITEMS/Search
    public async Task<IActionResult> Search()
    {
        return View();
    }

    // POST: ITEMS/Search
    [HttpPost]
    public async Task<IActionResult> Search(decimal price)
    {
        if (price > 0)
        {
            return RedirectToAction("SearchedList", new { price });
        }
        else{
            ModelState.AddModelError(string.Empty, "Please enter a price greater than $0.00.");
            return View();
        }
        
    }

    // GET:ITEMS/SearchedList
    public async Task<IActionResult> SearchedList(decimal price)
    {
        var items = from i in _context.Items
                    select i;
        items = items.Where(s => s.Price >= price).OrderByDescending(s => s.Price);
        if (!items.Any())
        {
            ModelState.AddModelError(string.Empty, "No items found of the specified price or more.");
            return View("Search");
        }
        return View(await items.ToListAsync());
    }
}
//Milestone 7 done 
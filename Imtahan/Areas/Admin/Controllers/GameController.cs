using System.Net;
using System.Threading.Tasks;
using Imtahan.Context;
using Imtahan.Helper;
using Imtahan.Models;
using Imtahan.ViewModel.Game;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Imtahan.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize]
public class GameController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly string _folderPath;

    public GameController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
        _folderPath = Path.Combine(_env.WebRootPath, "assets", "images");
    }

    public async Task<IActionResult> Index()
    {
        await _sendCategoriesWithViewBag();
        var games = await _context.Games.Select(g => new GameGetVM()
        {
            Id=g.Id,
            Title=g.Title,
            Price=g.Price,
            CategoryName=g.Category.Name,
            Image=g.Image
        }).ToListAsync();
        return View(games);
    }

    public async Task<IActionResult> Create()
    {
        await _sendCategoriesWithViewBag();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(GameCreateVM vm)
    {
        await _sendCategoriesWithViewBag();
        if (!ModelState.IsValid)
            return View(vm);
        var existCategory = await _context.Categories.FindAsync(vm.CategoryId);
        if (existCategory is null)
            return NotFound();

        if (!vm.Image.CheckSize(2))
        {
            ModelState.AddModelError("Image", "Seklin olcusu max 2mb ola biler");
            return View(vm);
        }
        if (!vm.Image.CheckType("image"))
        {
            ModelState.AddModelError("Image", "Image tipli sekil yukleyin");
            return View(vm);
        }
        string uniqueFileName = await vm.Image.FileUploadAsync(_folderPath);

        Game game = new()
        {
            Title = vm.Title,
            Price = vm.Price,
            Image = uniqueFileName,
            CategoryId = vm.CategoryId
        };
        await _context.Games.AddAsync(game);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var game = await _context.Games.FindAsync(id);
        if (game is null)
            return NotFound();
        _context.Games.Remove(game);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }


    public async Task<IActionResult> Update(int id)
    {
        await _sendCategoriesWithViewBag();
        var game = await _context.Games.Include(g => g.Category).FirstOrDefaultAsync();
        if (game is null)
            return NotFound();
        GameUpdateVM vm = new()
        {
            Price = game.Price,
            Title = game.Title,
            CategoryId = game.Category.Id,
            Id = game.Id
        };
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Update(GameUpdateVM vm)
    {
        await _sendCategoriesWithViewBag();
        if (!ModelState.IsValid)
            return View(vm);
        var existCategory = await _context.Categories.FindAsync(vm.CategoryId);
        if (existCategory is null)
            return NotFound();
        if (!vm.Image?.CheckSize(2)??false)
        {
            ModelState.AddModelError("Image", "Seklin olcusu max 2mb ola biler");
            return View(vm);
        }
        if (!vm.Image?.CheckType("image")??false)
        {
            ModelState.AddModelError("Image", "Image tipli sekil yukleyin");
            return View(vm);
        }

        var existGame = await _context.Games.FindAsync(vm.Id);
        if (existGame is null)
            return NotFound();

        if (vm.Image is not null)
        {
            string newImagePath = await vm.Image.FileUploadAsync(_folderPath);
            string oldImagePath = Path.Combine(_folderPath, existGame.Image);
            ExtensionMethod.DeleteFile(oldImagePath);
            existGame.Image = newImagePath;
        }
        existGame.Price = vm.Price;
        existGame.Title = vm.Title;
        existGame.CategoryId = vm.CategoryId;
        _context.Games.Update(existGame);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task _sendCategoriesWithViewBag()
    {
        var categories = await _context.Categories.Select(c => new SelectListItem()
        {
            Value=c.Id.ToString(),
            Text=c.Name
        }).ToListAsync();
        ViewBag.Category = categories;
    }
}

using System.Threading.Tasks;
using Imtahan.Context;
using Imtahan.ViewModel.Game;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Imtahan.Controllers;
[Authorize]


public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var games = await _context.Games.Select(g => new GameGetVM()
        {
            Id=g.Id,
            Image=g.Image,
            Price=g.Price,
            Title=g.Title,
            CategoryName=g.Category.Name
        }).ToListAsync();
        return View(games);
    }
}

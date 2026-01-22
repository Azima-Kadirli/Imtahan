using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Imtahan.ViewModel.Game
{
    public class GameGetVM
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; }
        public string CategoryName { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Imtahan.ViewModel.Game
{
    public class GameUpdateVM
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        [MinLength(5)]
        public string Title { get; set; }
        [Required]
        [Precision(10,2)]
        public decimal Price { get; set; }
        public IFormFile? Image { get; set; }
        [Required]
        public int CategoryId { get; set; }
    }
}

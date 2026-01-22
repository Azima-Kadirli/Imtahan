using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Imtahan.ViewModel.Game
{
    public class GameCreateVM
    {
        [Required]
        [MaxLength(50)]
        [MinLength(5)]
        public string Title { get; set; }
        [Required]
        [Precision(10,2)]
        public decimal Price { get; set; }
        [Required]
        public IFormFile Image { get; set; }
        [Required]
        public int CategoryId { get; set; }
    }
}

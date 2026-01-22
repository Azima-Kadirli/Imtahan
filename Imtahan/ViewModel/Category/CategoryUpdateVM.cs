using System.ComponentModel.DataAnnotations;

namespace Imtahan.ViewModel.Category
{
    public class CategoryUpdateVM
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        [MinLength(3)]
        public string Name { get; set; }
    }
}

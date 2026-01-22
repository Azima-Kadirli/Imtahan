using System.ComponentModel.DataAnnotations;

namespace Imtahan.ViewModel.Category
{
    public class CategoryCreateVM
    {
        [Required]
        [MaxLength(50)]
        [MinLength(3)]
        public string Name { get; set; }
    }
}

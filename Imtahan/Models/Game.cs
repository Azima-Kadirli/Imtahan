using Imtahan.Models.Common;

namespace Imtahan.Models
{
    public class Game:BaseEntity
    {
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}

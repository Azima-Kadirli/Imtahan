using Imtahan.Models.Common;

namespace Imtahan.Models
{
    public class Category:BaseEntity
    {
        public string Name { get; set; }
        public ICollection<Game> Games { get; set; }
    }
}

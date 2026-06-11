using Exam8.Models.Base;

namespace Exam8.Models
{
    public class Color : BaseEntity
    {
        public string Image { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}

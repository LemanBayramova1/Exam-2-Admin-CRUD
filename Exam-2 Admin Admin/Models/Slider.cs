using System.ComponentModel.DataAnnotations.Schema;
using Exam_2_Admin_Admin.Models.Base;

namespace Exam_2_Admin_Admin.Models
{
    public class Slider: BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string? ImageUrl { get; set; }
        [NotMapped]
        public IFormFile ImageFile { get; set; }
    }
}

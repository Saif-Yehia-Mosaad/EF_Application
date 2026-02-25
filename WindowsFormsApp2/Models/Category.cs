using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WindowsFormsApp2.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}
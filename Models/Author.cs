using System.ComponentModel.DataAnnotations;

namespace Matean_Razvan_Laborator2.Models
{
    public class Author
    {
        public int ID { get; set; }

        [Required, StringLength(30)]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string LastName { get; set; } = string.Empty;
        public ICollection<Book>? Books { get; set; }
        [Display(Name = "Full Name")]
        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }
    }
}

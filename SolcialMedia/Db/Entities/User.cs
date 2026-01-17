using System.ComponentModel.DataAnnotations;

namespace SolcialMedia.Db.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public ICollection<Follow> Following { get; set; }

        [Required]
        public ICollection<Follow> Followers { get; set; }
    }
}

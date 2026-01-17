using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolcialMedia.Db.Entities
{
    public class Follow
    {
        [Key]
        [Required]
        public int Id { get; set; }

        [Required]
        public int IdFollowing { get; set; }

        [ForeignKey(nameof(IdFollowing))]
        public User userFolowing { get; set; }

        [Required]
        public int IdFollower { get; set; }

        [ForeignKey(nameof(IdFollower))]
        public User userFolower { get; set; }
    }
}

namespace SolcialMedia.Entities
{
    public class UserDto
    {
        public int Id { get; set; }
        public int[] FollowingIds { get; set; }
        public int[] FollowerIds { get; set; }
    }
}

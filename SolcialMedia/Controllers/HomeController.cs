using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SolcialMedia.Db;
using SolcialMedia.Db.Entities;
using SolcialMedia.Entities;

namespace SolcialMedia.Controllers
{
    [Route("/users")]
    public class UserController : Controller
    {
        ApplicationDbContext _context { get; set; }
        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("/{id:int}")]
        public UserDto GetInfo([FromRoute] int id)
        {
            int[] followers = _context.Follows.Where(f => f.IdFollowing == id).Select(f => f.Id).ToArray();
            int[] following = _context.Follows.Where(f => f.IdFollower == id).Select(f => f.Id).ToArray();
            return new UserDto { Id = id, FollowingIds = following, FollowerIds = followers };
        }

        [HttpGet("/{id:int}/followers")]
        public int[] GetFollows([FromRoute] int id)
        {
            return _context.Follows.Where(f => f.IdFollower == id).Select(f => f.Id).ToArray();
        }

        [HttpGet("/{id:int}/following")]
        public int[] GetFollowers([FromRoute] int id)
        {
            return _context.Follows.Where(f => f.IdFollower == id).Select(f => f.Id).ToArray();
        }

        [HttpPost("/{idUser:int}/{id:int}/follow")]
        public void Follow([FromRoute] int idUser, [FromRoute] int id)
        {
            _context.Follows.Add(new Follow { IdFollowing = idUser, IdFollower = id });
            _context.SaveChanges();
        }

        [HttpDelete("/{idUser:int}/{id:int}/follow")]
        public IActionResult Unfollow([FromRoute] int idUser, [FromRoute] int id)
        {
            List<Follow> followsToRemove = _context.Follows.Where(f => f.IdFollower == idUser && f.IdFollowing == id).ToList();
            if (followsToRemove.Count > 0) { return NotFound(); }
            else 
            {
                _context.Follows.RemoveRange(followsToRemove);
                _context.SaveChanges();
                return NoContent();
            }
        }
    }
}

using Dependency_Injection11.Managers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Dependency_Injection11.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassRoomController : ControllerBase
    {
        private readonly ClassRoom _classRoom;

        public ClassRoomController(ClassRoom classRoom)
        {
            _classRoom = classRoom;
        }

        [HttpGet("teacher-info")]
        public IActionResult GetTeacherInfo()
        {
            return Ok(_classRoom.GetTeacherInfo());
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using StringChangeLibrary;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StringController : ControllerBase
    {
        private readonly StringClass _libraryObject;

        public StringController(StringClass libraryObject)
        {
            _libraryObject = libraryObject;
        }

        [HttpGet]
        public IActionResult GetSorted(string value)
        {
            var result = _libraryObject.SortWords(value);
            return Ok(result);
        }
    }
}
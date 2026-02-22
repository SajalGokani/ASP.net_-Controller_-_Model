using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System__assignment_2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        [HttpGet]
        public ActionResult<string> GetAllBooks()
        {
            return "Here are all the books!";
        }
        [HttpGet("{id}")]
        public ActionResult<string> GetAllBooksById(int id)
        {
            return $"Here is the book record with ID: {id}";
        }

        [HttpPost]
        public ActionResult<string> CreateBook()
        {
            return "New book added to library!";
        }

        [HttpPut]
        public ActionResult<string> EditBooks()
        {
            return "The book information has been edited";
        }

        [HttpDelete]
        public ActionResult<string> DeleteBook()
        {
            return "The book has been deleted from the library";
        }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System__assignment_2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BorrowingController : ControllerBase
    {
        // GET: api/borrowing
        [HttpGet]
        public ActionResult<string> GetListOfBorrowedBooks()
        {
            return "Here is the list of borrowed books!";
        }

        // GET: api/borrowing/1
        [HttpGet("{id}")]
        public ActionResult<string> GetBorrowingById(int id)
        {
            return $"Here is the borrowing record with ID: {id}";
        }

        // POST: api/borrowing
        [HttpPost]
        public ActionResult<string> BookBorrowed()
        {
            return "A new book borrowing record has been created!";
        }

        // PUT: api/borrowing
        [HttpPut]
        public ActionResult<string> EditBorrowing()
        {
            return "The borrowing record has been edited!";
        }

        // DELETE: api/borrowing
        [HttpDelete]
        public ActionResult<string> DeleteBorrower()
        {
            return "The borrowing record has been deleted!";
        }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System__assignment_2.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ReaderController : ControllerBase
	{
		// GET: api/reader
		[HttpGet]
		public ActionResult<string> GetReaders()
		{
			return "Here are all the readers!";
		}

		// POST: api/reader
		[HttpPost]
		public ActionResult<string> AddReader()
		{
			return "A new reader has been added!";
		}

		// PUT: api/reader
		[HttpPut]
		public ActionResult<string> EditReader()
		{
			return "The reader's information has been edited!";
		}

		// DELETE: api/reader
		[HttpDelete]
		public ActionResult<string> DeleteReader()
		{
			return "The reader has been deleted from the system!";
		}

		// GET: api/reader/1
		[HttpGet("{id}")]
		public ActionResult<string> GetReaderById(int id)
		{
			return $"Here is the reader with ID: {id}";
		}
	}
}

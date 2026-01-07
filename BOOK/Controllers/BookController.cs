using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Book.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private static List<BookWeb> books = new List<BookWeb>()
        {
        new BookWeb { BookId = 1, BookTitle = "C# Basics", Author = "Ali" },
        new BookWeb { BookId = 2, BookTitle = "ASP.NET Core", Author = "Ahmed" }

        };
        [HttpGet]
        public IActionResult GetALL()
        {
            return Ok(books);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var book = books.FirstOrDefault(b => b.BookId == id);
            return Ok(book);
        }
        [HttpPost]
        public IActionResult Create(BookWeb book)
        {
            books.Add(book);
            return Ok(books);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, BookWeb updatedBook)
        {
            var book = books.FirstOrDefault(b => b.BookId == id);
            book.BookTitle = updatedBook.BookTitle;
            book.Author = updatedBook.Author;
            return Ok(book);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var book = books.FirstOrDefault(b => b.BookId == id);
            books.Remove(book);
            return Ok(books);
        }
    }



}
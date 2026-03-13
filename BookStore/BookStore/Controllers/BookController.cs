using BookStore.Data;
using BookStore.Model;
using BookStore.Repository;
using BookStore.UnitOfWork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IReposiotry<Book> bookRepo;
        private readonly UnitOFWork unitOFWork;

        public BookController(IReposiotry<Book> BookRepo,UnitOFWork unitOFWork)
        {
            bookRepo = BookRepo;
            this.unitOFWork = unitOFWork;
            //List<Book> books;
            //books.FirstOrDefault()
        }
        [HttpGet]
        public async  Task<IActionResult> GetAll()
        {
            List<Book> Books=(await bookRepo.GetAllAsync()).ToList();
            return Ok(Books);
        }

        [HttpPost]
        public async Task<IActionResult> add(Book book)
        {
            if(ModelState.IsValid)
            {
                await bookRepo.Add(book);
                // await bookRepo.Save();
                unitOFWork.SaveAndCommit();
                return Ok("Sucess");
            }
            return BadRequest(ModelState);
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (ModelState.IsValid)
            {
                await bookRepo.Delete(id);
                //await bookRepo.Save();
                unitOFWork.SaveAndCommit();

                return Ok("Sucess");
            }
            return BadRequest(ModelState);
        }
    }
}

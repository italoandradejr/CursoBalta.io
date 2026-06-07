using Microsoft.AspNetCore.Mvc;
using MyWebAPI.Data;
using MyWebAPI.Models;

namespace MyWebAPI.Controllers
{
    [ApiController]
    public class HomeController : ControllerBase
    {
        [HttpGet]
        [Route("/")]
        public IActionResult Get([FromServices] AppDbContext context)
        {
            return Ok(context.TodoSet.ToList());
        }


        [HttpGet]
        [Route("/{id:int}")]
        public IActionResult GetById([FromRoute] int id, [FromServices] AppDbContext context)
        {
            var todos = context.TodoSet.FirstOrDefault(x => x.Id == id);
            if(todos == null)
            {
                return NotFound();
            }
            return Ok(todos);
        }


        [HttpPost]
        [Route("/")]
        public IActionResult Post([FromBody] TodoModel todo, [FromServices] AppDbContext context)
        {
            context.TodoSet.Add(todo);
            context.SaveChanges();
            return Created($"/{todo.Id}", todo);
        }


        [HttpPut]
        [Route("/{id:int}")]
        public IActionResult Put([FromRoute] int id, [FromBody] TodoModel todo, [FromServices] AppDbContext context)
        {
            var model = context.TodoSet.FirstOrDefault(x=>x.Id == id);

            if (model == null)
            {
                return NotFound();
            }

            model.Title = todo.Title;
            model.Done = todo.Done;

            context.TodoSet.Update(model);
            context.SaveChanges();
            return Ok(model);
        }


        [HttpDelete]
        [Route("/{id:int}")]
        public IActionResult Delete([FromRoute] int id, [FromServices] AppDbContext context)
        {
            var model = context.TodoSet.FirstOrDefault(x => x.Id == id);

            if (model == null)
            {
                return NotFound();
            }

            context.TodoSet.Remove(model);
            context.SaveChanges();
            return Ok(model);
        }
    }
}

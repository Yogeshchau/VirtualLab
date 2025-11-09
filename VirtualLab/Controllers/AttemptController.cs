using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VirtualLab._2__Service.Interface;
using VirtualLab._3__Domain.ViewModel;

namespace VirtualLab.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttemptController : ControllerBase
    {

        private readonly IAttemptandProgress _attemptandProgress;


        public AttemptController(IAttemptandProgress attemptandProgress)
        {

            _attemptandProgress = attemptandProgress;

        }

        [HttpPost("InsertData")]

        public IActionResult InsertAttempt(AttemptModel attempt)
        {


            if (attempt == null)
            {

                return BadRequest("Attempt is empty");
            }

            _attemptandProgress.InsertAttempt(attempt);


            return Ok(new { message = " Data insert Successfully" });
        }

        [HttpGet("DataGetbyId/{id}")]
        public IActionResult GetById( Guid id)
        {
            var attempt = _attemptandProgress.GetById(id);

            if (attempt == null)
                return NotFound(); // return 404 if attempt not found

            return Ok(attempt); // return the attempt object as JSON
        }


        [HttpPut("Update")]

        public IActionResult Update(AttemptModel updatemodel)
        {

            var attempt = _attemptandProgress.AttemptUpdate(updatemodel);

            if(attempt==null)
            {
                return NotFound();
            }
            else
            {
                return Ok(attempt);
            }
        }




    }
}

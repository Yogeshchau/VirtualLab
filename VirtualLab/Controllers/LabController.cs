using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VirtualLab._2__Service.Interface;
using VirtualLab._3__Domain.ViewModel;

namespace VirtualLab.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LabController : ControllerBase
    {

          private readonly ILab _lab;

        public LabController(ILab lab)
        {
            _lab = lab;
        }

        [HttpPost("InsertData")]
        public IActionResult InsertData(LabModel model)
        {
          

            if (model == null)
            {
                return BadRequest("Invalid data");
            }
            _lab.InsertData(model);

            return Ok(new {message="Insert data Successfully"});

        }


        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var labs = _lab.FetchAllRecords();  // returns List<LabModel> with Steps
            return Ok(labs);
        }


        [HttpDelete("DeleteById/{id}")]

        public IActionResult DeleteRecordById(Guid id)
        {
            int result = _lab.DeleteRecordById(id);

            if (result == 0)
            {
                return NotFound(new { message = "Record not found" });
            }

            return Ok(new { message = "Record deleted successfully" });
        }


        [HttpGet("GetById/{id}")]
        public IActionResult FetchRecordById(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest("Invalid Id");

            var lab = _lab.FetchRecordById(id); // database से fetch
            if (lab == null)
                return NotFound("No record found for this Id");

            return Ok(lab);
        }








    }




}


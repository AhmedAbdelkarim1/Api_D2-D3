using Api_Day2.Core.Dtos;
using Api_Day2.Core.Models;
using Api_Day2.Models;
using Api_Day2.UoW;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_Day2.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class StudentsController : ControllerBase
	{
		private readonly IMapper _mapper;
		private readonly IUnitOfWork _studentRepo;


		public StudentsController(IMapper mapper, IUnitOfWork studentRepo)
		{
			_mapper = mapper;
			_studentRepo = studentRepo;
		}

		[HttpGet]
		public IActionResult Get( int pageNumber = 1, int pageSize = 10)
		{
			if(pageNumber < 1)
				pageNumber = 1;

			if(pageSize < 1 || pageSize > 50)
				pageSize = 10;

			if (!_studentRepo.Students.GetAll().Any())
				return NotFound();

			var students = _studentRepo.Students.GetAll().Include(s => s.Dept).Include(s => s.StSuperNavigation).ToList();
			var dtos = _mapper.Map<IEnumerable<StudentDto>>(students);
			
			var skipNumber = (pageNumber - 1) * pageSize;

			return Ok(dtos.Skip(skipNumber).Take(pageSize));
		}

		[HttpPost]
		[Consumes("application/json")]
		[Produces("application/json")]
		public IActionResult Add(CreateStudentDto model)
		{
			if (!ModelState.IsValid)
				return BadRequest(model);

			var student = _mapper.Map<Student>(model);

			_studentRepo.Students.Add(student);
			_studentRepo.SaveChanges();

			return Ok();
		}

		[HttpPut("{id}")]
		public IActionResult Edit(int id, EditStudentDto model)
		{
			var students = _studentRepo.Students.GetAll().ToList();
			if (model is null || model.StId != id)
				return BadRequest();

			var student = _studentRepo.Students.GetById(id);

			if (student is null)
				return NotFound();

			student = _mapper.Map(model,student);

			_studentRepo.Students.Update(student);
			_studentRepo.SaveChanges();
			return Ok(students);
		}

		[HttpDelete]
		public IActionResult Delete(int id)
		{
			var student = _studentRepo.Students.GetById(id);

			if (student is null)
				return NotFound();

			_studentRepo.Students.Remove(student);
			_studentRepo.SaveChanges();

			return NoContent();
		}

		[HttpGet("/api/stu/{text}")]
		public IActionResult Search(string text)
		{
			var students = new List<Student>();
			IEnumerable<StudentDto> dtos = new List<StudentDto>();
			if (!string.IsNullOrEmpty(text))
			{
				students = _studentRepo.Students.GetAll().Where(s => s.StFname.Contains(text) || s.StLname.Contains(text)).ToList();
				dtos = _mapper.Map<IEnumerable<StudentDto>>(students);
			}

			return Ok(dtos);
		}






		//[HttpGet("{id}")]
		//public ActionResult GetById(int id)
		//{
		//	var model = _context.Courses.Find(id);

		//	if (model is null)
		//		return NotFound();

		//	return Ok(model);
		//}

		//[HttpGet("/api/crs/{name}")]
		//public ActionResult GetByName(string name)
		//{
		//	var model = _context.Courses.SingleOrDefault(c => c.Crs_name == name);

		//	if (model is null)
		//		return NotFound();

		//	return Ok(model);
		//}
	}
}

using Api_Day2.Core.Dtos;
using Api_Day2.Core.Models;
using Api_Day2.Models;
using Api_Day2.UoW;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_Day2.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class DepartmentsController : ControllerBase
	{
		private readonly IMapper _mapper;
		private readonly IUnitOfWork _departmentRepo;

		public DepartmentsController(IMapper mapper, IUnitOfWork departmentRepo)
		{
			_mapper = mapper;
			_departmentRepo = departmentRepo;
		}

		[HttpGet]
		public IActionResult Get()
		{
			if (!_departmentRepo.Departments.GetAll().Any())
				return NotFound();

			var departments = _departmentRepo.Departments.GetAll().Include(d => d.Students).ToList();
			var dtos = _mapper.Map<IEnumerable<DepartmentDto>>(departments);

			return Ok(dtos);
		}

		[HttpPost]
		public IActionResult Add(CreateDepartmentDto model)
		{
			if (!ModelState.IsValid)
				return BadRequest(model);

			var department = _mapper.Map<Department>(model);
			_departmentRepo.Departments.Add(department);
			_departmentRepo.SaveChanges();

			return Ok();
		}

		[HttpPut("{id}")]
		public IActionResult Edit(int id, EditDepartmentDto model)
		{
			var departments =_departmentRepo.Departments.GetAll().ToList();
			if (model is null || model.DeptId != id)
				return BadRequest();

			var department = _departmentRepo.Departments.GetById(id);

			if (department is null)
				return NotFound();

			department = _mapper.Map(model,department);

			_departmentRepo.Departments.Update(department);
			_departmentRepo.SaveChanges();
			return Ok(departments);
		}

		[HttpDelete]
		public IActionResult Delete(int id)
		{
			var department = _departmentRepo.Departments.GetById(id);

			if (department is null)
				return NotFound();

			_departmentRepo.Departments.Remove(department);
			_departmentRepo.SaveChanges();

			return NoContent();
		}
	}
}

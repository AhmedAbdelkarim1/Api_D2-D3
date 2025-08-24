using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Api_Day2.Models;

namespace Api_Day2.Core.Dtos
{
	public class DepartmentDto
	{
		public string? DeptName { get; set; }

		public string? DeptDesc { get; set; }

		public string? DeptLocation { get; set; }

		public int NOStudents { get; set; } 
	}
}
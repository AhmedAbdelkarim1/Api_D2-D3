using System.ComponentModel.DataAnnotations;

namespace Api_Day2.Core.Dtos
{
	public class CreateDepartmentDto
	{
		[Key]
		public int DeptId { get; set; }

		public string? DeptName { get; set; }

		public string? DeptDesc { get; set; }

		public string? DeptLocation { get; set; }
	}
}

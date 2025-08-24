using System.ComponentModel.DataAnnotations;

namespace Api_Day2.Core.Dtos
{
	public class StudentDto
	{
		[Key]
		public int StId { get; set; }
		public string? StFname { get; set; }
		public string? StLname { get; set; }
		public string? StAddress { get; set; }
		public int? StAge { get; set; }
		public string? DeptName { get; set; }
		public string? StSuperName { get; set; }

	}
}

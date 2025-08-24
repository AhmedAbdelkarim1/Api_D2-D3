using Api_Day2.Core.Dtos;
using Api_Day2.Models;
using AutoMapper;

namespace Api_Day2.Core.Mapping
{
	public class MappingProfile : Profile
	{
		public MappingProfile()
		{
			//Student
			CreateMap<Student, StudentDto>()
				.ForMember(dest => dest.DeptName, opt => opt.MapFrom(src => src.Dept.DeptName))
				.ForMember(dest => dest.StSuperName, opt => opt.MapFrom(src => src.StSuperNavigation.StFname));

			CreateMap<CreateStudentDto, Student>();
			CreateMap<EditDepartmentDto, Student>();

			//Department
			CreateMap<Department, DepartmentDto>()
				.ForMember(dest => dest.NOStudents, opt => opt.MapFrom(src => src.Students.Count()));

			CreateMap<CreateDepartmentDto, Department>();
			CreateMap<EditDepartmentDto, Department>();

		}
	}
}

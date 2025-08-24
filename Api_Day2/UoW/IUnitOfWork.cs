using Api_Day2.Models;
using Api_Day2.Repos;

namespace Api_Day2.UoW
{
	public interface IUnitOfWork
	{
		public IRepo<Student> Students { get;}
		public IRepo<Department> Departments  { get;}

		public void SaveChanges();
	}
}

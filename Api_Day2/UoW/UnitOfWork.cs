using Api_Day2.Core.Models;
using Api_Day2.Models;
using Api_Day2.Repos;

namespace Api_Day2.UoW
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly ApplicationDbContext _context;

		public UnitOfWork(ApplicationDbContext context)
		{
			_context = context;
		}

		public IRepo<Student> Students => new BaseRepo<Student>(_context);

		public IRepo<Department> Departments => new BaseRepo<Department>(_context);

		public void SaveChanges()
		{
			_context.SaveChanges();
		}
	}
}

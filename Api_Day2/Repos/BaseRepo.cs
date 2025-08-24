using Api_Day2.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Api_Day2.Repos
{
	public class BaseRepo<T> : IRepo<T> where T : class
	{
		private readonly ApplicationDbContext _context;


		public BaseRepo(ApplicationDbContext context)
		{
			_context = context;
		}

		public T Add(T entity)
		{
			_context.Set<T>().Add(entity);
			return entity;
		}

		public DbSet<T> GetAll() => _context.Set<T>();

		public T GetById(int id) => _context.Set<T>().Find(id)!;
			

		public void Remove(T entity) =>	_context.Remove(entity);

		public void Update(T entity) => _context.Set<T>().Update(entity);
	}
}

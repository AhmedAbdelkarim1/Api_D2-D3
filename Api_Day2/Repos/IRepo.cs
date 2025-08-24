using Microsoft.EntityFrameworkCore;

namespace Api_Day2.Repos
{
	public interface IRepo<T> where T : class
	{
		DbSet<T> GetAll();
		T Add(T entity);
		void Update(T entity);
		void Remove(T entity);

		T GetById(int id);

	}
}

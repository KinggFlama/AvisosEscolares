using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using AvisosAPI.Models.Entities;

namespace AvisosAPI.Repositories;

public class Repository<T> where T : class
{
    private readonly AvisosContext context;
    private readonly DbSet<T> tabla;

    public Repository(AvisosContext context)
    {
        this.context = context;
        tabla = context.Set<T>();
    }

    public IEnumerable<T> GetAll() =>
        tabla;

    public IEnumerable<T> Find(Expression<Func<T, bool>> predicate) =>
        tabla.Where(predicate);

    public T? GetById(int id) =>
        tabla.Find(id);

    public IEnumerable<T> GetAllWithIncludes(params string[] includes)
    {
        IQueryable<T> consulta = tabla;

        foreach (var incluir in includes)
            consulta = consulta.Include(incluir);

        return consulta;
    }

    public IEnumerable<T> FindWithIncludes(Expression<Func<T, bool>> predicate, params string[] includes)
    {
        IQueryable<T> consulta = tabla;

        foreach (var incluir in includes)
            consulta = consulta.Include(incluir);

        return consulta.Where(predicate);
    }

    public T? GetByIdWithIncludes(int id, params string[] includes)
    {
        IQueryable<T> consulta = tabla;

        foreach (var incluir in includes)
            consulta = consulta.Include(incluir);

        return consulta.FirstOrDefault(e => EF.Property<int>(e, "Id") == id);
    }

    public void Add(T entity) =>
        tabla.Add(entity);

    public void Update(T entity) =>
        tabla.Update(entity);

    public void Delete(T entity) =>
        tabla.Remove(entity);

    public void SaveChanges() =>
        context.SaveChanges();
}

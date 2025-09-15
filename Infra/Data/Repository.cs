using System.Collections.Concurrent;
using Usuario.Domain.Model;

namespace Usuario.Infra.Data;

public class Repository
{
    private readonly ConcurrentDictionary<Type, List<object>> _store = new();

    public int Add<T>(T obj) where T : BaseModel
    {
        var type = typeof(T);
        if (!_store.ContainsKey(type))
            _store[type] = new List<object>();

        obj.Id = GetLastId<T>() + 1;
        _store[type].Add(obj);
        return obj.Id;
    }

    public List<T> GetAll<T>() where T : BaseModel
    {
        return _store.ContainsKey(typeof(T))
            ? _store[typeof(T)].OfType<T>().ToList()
            : new List<T>();
    }

    public T? GetById<T>(int id) where T : BaseModel
    {
        return GetAll<T>().FirstOrDefault(x => x.Id == id);
    }

    private int GetLastId<T>() where T : BaseModel
    {
        return _store.ContainsKey(typeof(T)) && _store[typeof(T)].Any()
            ? _store[typeof(T)].OfType<T>().Max(x => x.Id)
            : 0;
    }

    public bool Update<T>(T obj) where T : BaseModel
    {
        var type = typeof(T);

        if (!_store.ContainsKey(type))
            return false;

        var list = _store[type].OfType<T>().ToList();
        var existing = list.FirstOrDefault(x => x.Id == obj.Id);

        if (existing == null)
            return false;

        _store[type].Remove(existing!);
        _store[type].Add(obj);

        return true;
    }

    public bool Remove<T>(int id) where T : BaseModel
    {
        var type = typeof(T);

        if (!_store.ContainsKey(type))
            return false;

        var list = _store[type].OfType<T>().ToList();

        var existing = list.FirstOrDefault(x => x.Id == id);
        if (existing == null)
            return false;

        _store[type].Remove(existing);

        return true;
    }
}

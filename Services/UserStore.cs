using UserManagementApi.Models;

namespace UserManagementApi.Services;

public sealed class UserStore
{
    private readonly object _lock = new();
    private readonly Dictionary<Guid, User> _users = new();

    public IReadOnlyList<User> GetAll()
    {
        lock (_lock) return _users.Values.OrderBy(user => user.Name).ToArray();
    }

    public User? Get(Guid id)
    {
        lock (_lock) return _users.GetValueOrDefault(id);
    }

    public User? TryCreate(string name, string email)
    {
        lock (_lock)
        {
            if (_users.Values.Any(user => string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase)))
                return null;

            var created = new User(Guid.NewGuid(), name, email, DateTimeOffset.UtcNow);
            _users.Add(created.Id, created);
            return created;
        }
    }

    public UpdateResult Update(Guid id, string name, string email)
    {
        lock (_lock)
        {
            if (!_users.ContainsKey(id)) return UpdateResult.NotFound;
            if (_users.Values.Any(user => user.Id != id &&
                string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase)))
                return UpdateResult.EmailConflict;

            _users[id] = _users[id] with { Name = name, Email = email };
            return UpdateResult.Updated;
        }
    }

    public bool Delete(Guid id)
    {
        lock (_lock) return _users.Remove(id);
    }
}

public enum UpdateResult { Updated, NotFound, EmailConflict }

namespace C__Preply;

public class AccessService
{
    private Dictionary<string, User> _users = new Dictionary<string, User>(StringComparer.OrdinalIgnoreCase);

    private HashSet<string> admissiblePermissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Read",
            "Write",
            "Delete"
        };

    public void AddUser(User user)
    {
        if (string.IsNullOrWhiteSpace(user.Login))
        {
            throw new ArgumentException("Login can't be empty!");
        }

        if (_users.ContainsKey(user.Login))
        {
            throw new ArgumentException("Login already exists!");
        }

        _users.Add(user.Login, user);
    }

    public User? FindUser(string login)
    {
        if (_users.TryGetValue(login, out User? user))
        {
            return user;
        }

        return null;
    }

    private void ValidatePermission(string permission)
    {
        if (!admissiblePermissions.Contains(permission))
        {
            throw new ArgumentException("Permission doesn't exist!");
        }
    }

    private User GetUserOrThrow(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Login can't be empty!");
        }

        User? user = FindUser(login);

        if (user == null)
        {
            throw new ArgumentException("User doesn't exist!");
        }

        return user;
    }

    public bool GrantPermission(string login, string permission)
    {
        ValidatePermission(permission);
        User user = GetUserOrThrow(login);

        return user.GrantPermission(permission);
    }

    public bool RevokePermission(string login, string permission)
    {
        ValidatePermission(permission);
        User user = GetUserOrThrow(login);

        return user.RevokePermission(permission);
    }

    public bool HasPermission(string login, string permission)
    {
        ValidatePermission(permission);
        User user = GetUserOrThrow(login);

        return user.HasPermission(permission);
    }
    
    public List<string> GetPermissions(string login)
    {
        User user = GetUserOrThrow(login);

        return user.GetPermissions();
    }
}
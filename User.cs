namespace C__Preply;

public class User
{
    public string Login { get; }
    private HashSet<string> permission = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    public User(string login)
    {
        Login = login;
    }
    
    public bool GrantPermission(string newPermission)
    {
        return permission.Add(newPermission);
    }
    
    
    public bool RevokePermission(string removedPermission)
    {
        return permission.Remove(removedPermission);
    }

    public bool HasPermission(string checkedPermission)
    {
        return permission.Contains(checkedPermission);
    }
    
    public List<string> GetPermissions()
    {
        return new List<string>(permission);
    }
}
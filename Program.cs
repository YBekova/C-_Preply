using C__Preply;

AccessService service = new AccessService();

while (true)
{
    Console.WriteLine("1. Add user");
    Console.WriteLine("2. Grant permission");
    Console.WriteLine("3. Revoke permission");
    Console.WriteLine("4. Check permission");
    Console.WriteLine("5. Show user permissions");
    Console.WriteLine("0. Exit");

    Console.Write("Choose an option: ");
    string choice = Console.ReadLine() ?? "";

    try
    {
        switch (choice)
        {
            case "1":
                Console.Write("Enter login: ");
                var login = Console.ReadLine() ?? "";

                User user = new User(login);
                service.AddUser(user);

                Console.WriteLine("User added successfully!");
                break;

            case "2":
                Console.Write("Enter login: ");
                var grantLogin = Console.ReadLine() ?? "";

                Console.Write("Enter permission: ");
                var grantPermission = Console.ReadLine() ?? "";

                if (service.GrantPermission(grantLogin, grantPermission))
                {
                    Console.WriteLine("Permission granted successfully!");
                }
                else
                {
                    Console.WriteLine("User already has this permission!");
                }

                break;

            case "3":
                Console.Write("Enter login: ");
                var revokeLogin = Console.ReadLine() ?? "";

                Console.Write("Enter permission: ");
                var revokePermission = Console.ReadLine() ?? "";

                if (service.RevokePermission(revokeLogin, revokePermission))
                {
                    Console.WriteLine("Permission revoked successfully!");
                }
                else
                {
                    Console.WriteLine("Permission not found. No changes.");
                }

                break;

            case "4":
                Console.Write("Enter login: ");
                var checkLogin = Console.ReadLine() ?? "";

                Console.Write("Enter permission: ");
                var checkPermission = Console.ReadLine() ?? "";

                if (service.HasPermission(checkLogin, checkPermission))
                {
                    Console.WriteLine("Access granted!");
                }
                else
                {
                    Console.WriteLine("Access denied!");
                }

                break;

            case "5":
                Console.Write("Enter login: ");
                var showLogin = Console.ReadLine() ?? "";

                List<string> permissions = service.GetPermissions(showLogin);

                if (permissions.Count == 0)
                {
                    Console.WriteLine("User has no permissions!");
                }
                else
                {
                    foreach (string permission in permissions)
                    {
                        Console.WriteLine(permission);
                    }
                }

                break;

            case "0":
                return;

            default:
                Console.WriteLine("Invalid option!");
                break;
        }
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
    }

    Console.WriteLine();
}
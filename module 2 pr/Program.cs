using System;
using System.Collections.Generic;

public class User
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }

    public User(string name, string email, string role)
    {
        Name = name;
        Email = email;
        Role = role;
    }
}

public class UserManager
{
    private List<User> users = new List<User>();

    private User FindUser(string email)
    {
        return users.Find(u => u.Email == email);
    }

    public void AddUser(string name, string email, string role)
    {
        if (FindUser(email) == null)
        {
            users.Add(new User(name, email, role));
            Console.WriteLine($"User {name} added.");
        }
        else
        {
            Console.WriteLine("User with this email already exists.");
        }
    }

    public void RemoveUser(string email)
    {
        var user = FindUser(email);
        if (user != null)
        {
            users.Remove(user);
            Console.WriteLine($"User {user.Name} removed.");
        }
        else
        {
            Console.WriteLine("User not found.");
        }
    }

    public void UpdateUser(string email, string newName, string newRole)
    {
        var user = FindUser(email);
        if (user != null)
        {
            user.Name = newName;
            user.Role = newRole;
            Console.WriteLine($"User {email} updated.");
        }
        else
        {
            Console.WriteLine("User not found.");
        }
    }

    public void ListUsers()
    {
        foreach (var u in users)
        {
            Console.WriteLine($"{u.Name} ({u.Email}) - {u.Role}");
        }
    }
}

class Program
{
    static void Main()
    {
        var manager = new UserManager();

        manager.AddUser("Ivan", "ivan@mail.com", "Admin");
        manager.AddUser("Anna", "anna@mail.com", "User");
        manager.ListUsers();

        manager.UpdateUser("anna@mail.com", "Anna Petrova", "Admin");
        manager.ListUsers();

        manager.RemoveUser("ivan@mail.com");
        manager.ListUsers();
    }
}


using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string choice;
        string filePath = "users.txt";
        bool exit = false;

        while (true)
        {
            Console.WriteLine("1. Login\n2. Register\n3. Exit");
            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    // login function
                    login(filePath);
                    break;
                case "2":
                    // register function
                    register(filePath);
                    break;
                case "3":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("You can only enter 1 & 2!");
                    continue;
            }

            if (exit)
            {
                break;
            }
        }
        
    }

    static void register(string filePath)
    {
        string username;
        string password;

        Console.WriteLine("Enter a Username: ");
        username = Console.ReadLine().ToLower();

        Console.WriteLine("Enter your Password: ");
        password = Console.ReadLine().ToLower();

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            Console.WriteLine("Username or Password cannot be empty!");
            return;
        }

        if (File.Exists(filePath))
        {
            foreach (var line in File.ReadAllLines(filePath))
            {
                var parts = line.Split(',');
                if (parts.Length == 2 && parts[0] == username)
                {
                    Console.WriteLine("Username already exists!");
                    return;
                }
            }
        }

        try
        {
            // appends text to file then closes it (description xD)
            File.AppendAllText(filePath, $"{username},{password}\n");
            Console.WriteLine("Registered Successfully!");
        } catch(Exception e)
        {
            Console.WriteLine($"Something went wrong: {e.Message}");
        }
        
    }

    static void login(string filePath)
    {
        // check filepath
        if (!File.Exists(filePath))
        {
            Console.WriteLine("No users found. Please first Register!");
            return;
        }

        string username;
        string password;
        string[] lines;
        string[] parts;
        bool successfulLogin = false;

        Console.WriteLine("Enter your Username: ");
        username = Console.ReadLine().ToLower();

        Console.WriteLine($"Enter your Password for {username}: ");
        password = Console.ReadLine().ToLower();

        lines = File.ReadAllLines(filePath);

        foreach (string line in lines)
        {
            parts = line.Split(',');
            if (parts.Length == 2 && parts[0] == username && parts[1] == password)
            {
                successfulLogin = true;
                break;
            }
        }

        if (!successfulLogin)
        {
            Console.WriteLine("Login failed!");
            return;
        }
        Console.WriteLine("Login successful!");
        return;
    }
}
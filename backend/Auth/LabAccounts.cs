using System.Security.Cryptography;
using LiftService.Api.Data;
using LiftService.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LiftService.Api.Auth;

public static class LabAccounts
{
    public static async Task Initialize(AppDbContext db, IPasswordHasher<User> hasher)
    {
        string[] logins = ["watchman-a", "watchman-d", "master", "mechanic", "mechanic-2"];
        var users = await db.Users.Where(user => logins.Contains(user.Login)).OrderBy(user => user.Id).ToListAsync();
        if (users.Count != logins.Length)
            throw new InvalidOperationException("Сначала примените миграции учебной базы.");

        var credentials = new List<(string Login, string Password)>();
        foreach (var user in users.Where(user => user.PasswordHash is null))
        {
            var password = Convert.ToHexString(RandomNumberGenerator.GetBytes(12));
            user.PasswordHash = hasher.HashPassword(user, password);
            credentials.Add((user.Login, password));
        }

        await db.SaveChangesAsync();
        if (credentials.Count == 0)
            Console.WriteLine("Все учебные учётные записи уже настроены.");
        foreach (var (login, password) in credentials)
            Console.WriteLine($"{login}\t{password}");
    }
}

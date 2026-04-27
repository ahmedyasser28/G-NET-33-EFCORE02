using Microsoft.EntityFrameworkCore;

using var context = new EventHubContext();

context.Database.Migrate();

Console.WriteLine("Database is up to date and ready to use.");


using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using System.Globalization;

namespace c{
public class main{
    public static void Main(string[] v){
        var d = WebApplication.CreateBuilder(v);
        d.Services.AddSingleton<client>();
        var a = d.Build();
        a.MapGet("/", (client v) => "test");
        a.Run();
    }
}
public class client{
    public client(){
        var m = new ConnectionFactory{
            HostName ="127.0.0.1",
            Port = 5672,
            UserName = "guest",
            Password = "guest",
        };
        string t = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
        Console.Error.WriteLine(
            DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()
            +" BGN construct");
        _ = m.CreateConnection();
        Console.Error.WriteLine(
            DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()
            +" END construct");
    }
}
}
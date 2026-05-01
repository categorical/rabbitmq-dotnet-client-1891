using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;

namespace c{
public class main{
    public static void Main(string[] v){
        var m = new ConnectionFactory{
            HostName ="127.0.0.1",
            Port = 5672,
            UserName = "guest",
            Password = "guest",
        };
        Console.Error.WriteLine(
            DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()
            +" BGN connect");
        var conn = m.CreateConnection();
        Console.Error.WriteLine(
            DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()
            +" END connect");

        var d = WebApplication.CreateBuilder(v);
        d.Services.AddSingleton(conn);
        var a = d.Build();
        a.MapGet("/", (IConnection v) => "test");
        a.Run();
    }
}
}

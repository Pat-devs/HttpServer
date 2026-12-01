// listen to a response at port 8080

using System.Net;
using System.Text;
using System.Text.Json;

using HttpListener listener = new();

listener.Prefixes.Add("http://localhost:8080/");

listener.Start();

Console.WriteLine("Server is listening at http://localhost:8080");

while(true)
{
    HttpListenerContext context = await listener.GetContextAsync();

    HttpListenerRequest request = context.Request;
    HttpListenerResponse response = context.Response;

    Console.WriteLine($"{request.HttpMethod} {request.RawUrl}");

    // respond to the client...

    //string message = "Hello from my C# server";

    var data = new
    {
        id = 1,
        userId = 1,
        title = "Hello there",
        body = "I am writing from my own server"
    };

    string json = JsonSerializer.Serialize(data);

    byte[] buffer = Encoding.UTF8.GetBytes(json);


    response.StatusCode = 200;
    response.ContentType = "application/json";

    if (request.HttpMethod != "HEAD")
    {
        response.OutputStream.Write(buffer, 0, buffer.Length);
    }

    response.Close();

    
}
listener.Stop();
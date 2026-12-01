// listen to a response at port 8080

using System.Net;
using System.Text;

using HttpListener listener = new();

listener.Prefixes.Add("http://localhost:8080/");

listener.Start();

Console.WriteLine("Server is listening at http://localhost:8080");

while(true)
{
    HttpListenerContext context = listener.GetContext();

    HttpListenerRequest request = context.Request;
    HttpListenerResponse response = context.Response;

    Console.WriteLine($"{request.HttpMethod} {request.RawUrl}");

    // respond to the client...

    string message = "Hello from my C# server";

    byte[] buffer = Encoding.UTF8.GetBytes(message);


    response.StatusCode = 200;
    response.ContentType = "text/plain; charset=utf-8";

    if (request.HttpMethod != "HEAD")
    {
        response.OutputStream.Write(buffer, 0, buffer.Length);
    }

    response.Close();

    
}
listener.Stop();
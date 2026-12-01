// listen to a response at port 8080

using System.Net;

using HttpListener listener = new();

listener.Prefixes.Add("http://localhost:8080/");

listener.Start();

Console.WriteLine("Server is listening at http://localhost:8080");

HttpListenerContext context = listener.GetContext();

HttpListenerRequest request = context.Request;
HttpListenerResponse response = context.Response;

Console.WriteLine($"{request.HttpMethod} {request.RawUrl}");
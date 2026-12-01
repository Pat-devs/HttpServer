// listen to a response at port 8080

using System.Net;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Text.Json;

using HttpListener listener = new();

listener.Prefixes.Add("http://localhost:8080/");

listener.Start();

Console.WriteLine("Server is listening at http://localhost:8080");

// populate some data :)

List<Post> posts = new()
{
    new Post
    {
        Id = 1,
        UserId = 1,
        Title = "Kode C#",
        Body = "Prøve og feile"
    },
    new Post
    {
        Id = 2,
        UserId = 1,
        Title = "Kode Javascript",
        Body = "Prøve og teste"
    },
    new Post
    {
        Id = 3,
        UserId = 2,
        Title = "Designe noe CSS",
        Body = "Tralala"
    }
};


/* Routing ide : */

string path = request.Url.AbsolutePath;
string method = request.HttpMethod;

if (method == "GET" && path == "/posts")
{
    // get and return all posts (code)...
}
else if (method == "GET" && path == "/users")
{
    // get and return all users (code)...
}
else 
{
    // page we dont have "route logic for" (page not found)
    // Return status code 404 and a 404-ish message 
}


// improvement idea for handling request types & paths...
// semi pseduo-example
static async Task SendJsonAsync<T>(
    HttpListenerResponse response,
    T data,
    int statusCode = 200
)
{
    var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
    byte[] buffer = JsonSerializer.SerializeToUtf8Bytes(data, options);

    response.StatusCode = statusCode;
    response.ContentType = "application/json";
    response.ContentLength64 = buffer.Length;

    response.OutputStream.Write(buffer);
}


// GET /posts?userId=2

string userIdValue = "2";

if (userIdValue is null)
{
    await SendJsonAsync(response, posts);
}
else if (userIdValue)
{
    List<Post> filteredPosts = posts.Where(post => post.UserId == userIdValue)
}



/////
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


public class Post
{
    public int Id {get; set;} 
    public int UserId {get; set;} 
    public string Title {get; set;} 
    public string Body {get; set;} 
}
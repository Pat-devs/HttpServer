using System.Text;
string message = "Hællå from my C# særvær";

byte[] buffer = Encoding.UTF8.GetBytes(message);

Console.WriteLine(message.Length);
Console.WriteLine(buffer.Length);
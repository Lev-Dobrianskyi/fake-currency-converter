using System.Net;
using System.Net.Sockets;
using System.Text;

class Server
{
    static string[] currencies = {"EURO", "USD", "UAH", "DOGE" };
    static double[] values = { 12.9, 11.12, 0.25, 1 };
    static void Main(string[] args)
    {
        Socket server = new Socket(
             AddressFamily.InterNetwork,
             SocketType.Stream,
             ProtocolType.Tcp
            );

        server.Bind(new IPEndPoint(IPAddress.Any, 6000));
        Console.WriteLine($"Server started, IP: {server.LocalEndPoint}");
        server.Listen(10);
        while (true)
        {
            Socket client = server.Accept();

            Console.WriteLine($"Client: {client.RemoteEndPoint} connected at {DateTime.Now}");
            HandleClient(client);
        }
    }
    static async void HandleClient(Socket client)
    {
        ConsoleColor color = (ConsoleColor)new Random().Next(1, 15);
        int firstCur = -1;
        int secondCur = -1;
        while (true)
        {
            try
            {
                byte[] data = new byte[1024];
                int bytes = await client.ReceiveAsync(data);
                string text = Encoding.UTF8.GetString(data, 0, bytes);
                Console.ForegroundColor = color;
                Console.WriteLine($"{client.RemoteEndPoint} : {text}");
                Console.ForegroundColor = ConsoleColor.White;
                byte[] byteArray;
                if (firstCur != -1)
                {
                    secondCur = Array.IndexOf(currencies, text);
                    if (secondCur != -1)
                    {
                        client.Send(Encoding.UTF8.GetBytes("Your chosen currencies' value converted: " + (values[firstCur] / values[secondCur]).ToString() + " Write the first currency: "));
                        Console.WriteLine("Chosen currencies' value converted: " + (values[firstCur] / values[secondCur]).ToString());
                        firstCur = -1;
                        secondCur = -1;
                    }
                    else
                    {
                        client.Send(Encoding.UTF8.GetBytes("Second currency was not found"));
                    }
                }
                else
                {
                    firstCur = Array.IndexOf(currencies, text);
                    client.Send(Encoding.UTF8.GetBytes("Tried saving first currency"));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Client {client.RemoteEndPoint} disconnected at {DateTime.Now}");
                client.Close();
            }
        }
    }
}

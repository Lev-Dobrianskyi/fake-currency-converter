using System.Collections.Specialized;
using System.Net;
using System.Net.Sockets;
using System.Text;
class Client
{
    static void Main(string[] args)
    {
        Socket client = new Socket(
                 AddressFamily.InterNetwork,
                 SocketType.Stream,
                 ProtocolType.Tcp
             );

        client.Connect(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 6000));

        while (true)
        {
            string message = Console.ReadLine();
            byte[] data = Encoding.UTF8.GetBytes(message);
            client.Send(data);

            data = new byte[1024];
            int bytes = client.Receive(data);
            string text = Encoding.UTF8.GetString(data, 0, bytes);
            Console.WriteLine(text);
        }
    }
}

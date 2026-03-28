using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class ClientTCP
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        try
        {
            IPEndPoint ipEndP = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8000);
            Socket cliSock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            cliSock.Connect(ipEndP);
            Console.Write("Введіть число для перевірки на паліндром: ");
            string number = Console.ReadLine();

            byte[] data = Encoding.UTF8.GetBytes(number);
            cliSock.Send(data);

            byte[] buffer = new byte[1024];
            int bytesRead = cliSock.Receive(buffer);
            string result = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            Console.WriteLine($"Відповідь сервера: {result}");

            cliSock.Shutdown(SocketShutdown.Both);
            cliSock.Close();
            Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }
}
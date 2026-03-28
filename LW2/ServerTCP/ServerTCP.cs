using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Linq;

class ServerTCP
{
    static void Main()
    {
        IPEndPoint ipEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8000);
        Socket serverSock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        try
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            serverSock.Bind(ipEndPoint);
            serverSock.Listen(10); 
            Console.WriteLine("TCP Сервер запущено. Очікування підключення...");

            while (true)
            {
                Socket clientSock = serverSock.Accept();
                Console.WriteLine($"Клієнт під'єднався: {clientSock.RemoteEndPoint}");

                byte[] buffer = new byte[1024];
                int bytesRead = clientSock.Receive(buffer);
                string input = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                Console.WriteLine($"Отримано число: {input}");

                string result = IsPalindrome(input) ? "Yes" : "No";

                byte[] response = Encoding.UTF8.GetBytes(result);
                clientSock.Send(response);

                clientSock.Shutdown(SocketShutdown.Both);
                clientSock.Close();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    static bool IsPalindrome(string str)
    {
        if (string.IsNullOrEmpty(str)) return false;
        string cleaned = str.Replace(" ", "").ToLower();
        return cleaned.SequenceEqual(cleaned.Reverse());
    }
}
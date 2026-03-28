using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Linq;

class ServerUDP
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        int port = 8001;
        UdpClient udpServer = new UdpClient(port);

        Console.WriteLine($"UDP Сервер запущено на порту {port}. Очікування пакетів...");

        while (true)
        {
            IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);

            byte[] data = udpServer.Receive(ref remoteEP);
            string input = Encoding.UTF8.GetString(data);
            Console.WriteLine($"Отримано від {remoteEP}: {input}");

            string result = IsPalindrome(input) ? "Yes" : "No";

            byte[] response = Encoding.UTF8.GetBytes(result);
            udpServer.Send(response, response.Length, remoteEP);

            Console.WriteLine($"Відповідь '{result}' надіслана до {remoteEP}");
        }
    }

    static bool IsPalindrome(string str)
    {
        if (string.IsNullOrEmpty(str)) return false;
        string cleaned = str.Replace(" ", "").ToLower();
        return cleaned.SequenceEqual(cleaned.Reverse());
    }
}
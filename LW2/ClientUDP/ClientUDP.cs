using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class ClientUDP
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        UdpClient udpClient = new UdpClient();
        IPEndPoint serverEP = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8001);

        try
        {
            Console.Write("UDP: Введіть число для перевірки на паліндром: ");
            string number = Console.ReadLine();

            byte[] data = Encoding.UTF8.GetBytes(number);

            udpClient.Send(data, data.Length, serverEP);

            udpClient.Client.ReceiveTimeout = 5000;
            IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
            byte[] responseData = udpClient.Receive(ref remoteEP);

            string result = Encoding.UTF8.GetString(responseData);
            Console.WriteLine($"Відповідь сервера (через UDP): {result}");
        }
        catch (SocketException)
        {
            Console.WriteLine("Помилка: Сервер не відповів (пакет міг загубитися).");
        }
        finally
        {
            udpClient.Close();
        }

        Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
        Console.ReadKey();
    }
}
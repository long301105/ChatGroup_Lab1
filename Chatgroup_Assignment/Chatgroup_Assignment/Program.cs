using System.Net;
using System.Net.Sockets;
using System.Text;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Chatgroup_Assignment
{
    class Program
    {
        // Danh sách lưu trữ các client đang kết nối
        static List<TcpClient> clients = new List<TcpClient>();
        static readonly object _lock = new object();

        static void Main(string[] args)
        {
            int port = 8888;
            TcpListener listener = new TcpListener(IPAddress.Any, port);
            listener.Start();

            Console.WriteLine($"Server running at port {port}");
            Console.WriteLine($"IP server: {GetLocalIPAddress()}");
            Console.WriteLine("Waiting for clients...");

            // Vòng lặp liên tục chờ client kết nối
            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                lock (_lock) clients.Add(client);

                Console.WriteLine("A new client connected!");

                // Tạo luồng (thread) mới để xử lý tin nhắn của client này
                Thread t = new Thread(HandleClient);
                t.Start(client);
            }
        }

        // Hàm xử lý nhận tin nhắn từ 1 client và gửi cho mọi người
        static void HandleClient(object obj)
        {
            TcpClient client = (TcpClient)obj;
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[1024];

            try
            {
                while (true)
                {
                    int byteCount = stream.Read(buffer, 0, buffer.Length);
                    if (byteCount == 0) break; // Client ngắt kết nối

                    string message = Encoding.UTF8.GetString(buffer, 0, byteCount);
                    Console.WriteLine($"Received: {message}");
                    Broadcast(message, client);
                }
            }
            catch (Exception) { /* Xử lý lỗi ngắt kết nối đột ngột */ }
            finally
            {
                lock (_lock) clients.Remove(client);
                client.Close();
                Console.WriteLine("A client disconnected.");
            }
        }

        // Hàm gửi tin nhắn tới toàn bộ client (trừ người gửi)
        static void Broadcast(string message, TcpClient sender)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(message);
            lock (_lock)
            {
                foreach (TcpClient c in clients)
                {
                    if (c != sender) // Không gửi lại cho chính người vừa gửi
                    {
                        c.GetStream().Write(buffer, 0, buffer.Length);
                    }
                }
            }
        }

        // Hàm lấy IP LAN của máy tính
        static string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            return "127.0.0.1";
        }
    }
}

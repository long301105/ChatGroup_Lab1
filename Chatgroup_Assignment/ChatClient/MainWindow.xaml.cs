using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ChatClient
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        TcpClient client;
        NetworkStream stream;
        string username;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnConnect_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                username = txtUsername.Text;
                client = new TcpClient();
                // Kết nối tới IP nhập trên giao diện và Port 8888 của Server
                client.Connect(txtIP.Text, 8888);
                stream = client.GetStream();

                AddMessageToChat("System", "Connected to server!");

                // Tạo luồng riêng (Background thread) để liên tục lắng nghe tin nhắn từ Server
                Thread t = new Thread(ReceiveMessages);
                t.IsBackground = true;
                t.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot connect to server: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ReceiveMessages()
        {
            byte[] buffer = new byte[1024];
            try
            {
                while (true)
                {
                    int byteCount = stream.Read(buffer, 0, buffer.Length);
                    if (byteCount == 0) break; // Mất kết nối

                    string message = Encoding.UTF8.GetString(buffer, 0, byteCount);

                    
                    Dispatcher.Invoke(() =>
                    {
                        AddMessageToChat("", message); // Tin nhắn từ server gửi về đã có dạng
                    });
                }
            }
            catch
            {
                Dispatcher.Invoke(() =>
                {
                    AddMessageToChat("System", "Disconnected from server.");
                });
            }
        }

        private void BtnSend_Click(object sender, RoutedEventArgs e)
        {
            SendMessage();
        }

        private void TxtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            // Cho phép ấn Enter để gửi tin nhắn
            if (e.Key == Key.Enter)
            {
                SendMessage();
            }
        }

        private void SendMessage()
        {
            if (client == null || !client.Connected || string.IsNullOrWhiteSpace(txtMessage.Text)) return;

            string rawMessage = txtMessage.Text;
            string finalMessage = $"{username}: {rawMessage}";

            try
            {
                // Gửi tin nhắn lên Server
                byte[] buffer = Encoding.UTF8.GetBytes(finalMessage);
                stream.Write(buffer, 0, buffer.Length);

                // Hiển thị tin nhắn lên màn hình của chính mình
                AddMessageToChat("You", rawMessage);
                txtMessage.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to send message: " + ex.Message);
            }
        }

        // Hàm thêm tin nhắn vào khung chat và xử lý Emoji
        private void AddMessageToChat(string sender, string message)
        {
            // Thay thế text bằng Unicode Emojis
            string processedMsg = ParseEmojis(message);

            if (string.IsNullOrEmpty(sender))
                lbChatBox.Items.Add(processedMsg);
            else
                lbChatBox.Items.Add($"{sender}: {processedMsg}");

            
            lbChatBox.SelectedIndex = lbChatBox.Items.Count - 1;
            lbChatBox.ScrollIntoView(lbChatBox.SelectedItem);
        }

        // BỘ LỌC EMOJI
        private string ParseEmojis(string input)
        {
            return input.Replace("/-heart", "❤️")
                        .Replace("/-strong", "💪")
                        .Replace(":>", "😸")
                        .Replace(":o", "😲")
                        .Replace(":-((", "😢")
                        .Replace(":-h", "👋");
        }
    }
}
using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace CompressionServer
{
    internal class Program
    {
        private const int Port = 9000;
        private const long MaxFileSize = 200 * 1024 * 1024;
        private static readonly string BaseFolder =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ServerFiles");

        private static readonly string ReceivedFolder =
            Path.Combine(BaseFolder, "ReceivedFiles");

        private static readonly string CompressedFolder =
            Path.Combine(BaseFolder, "CompressedFiles");

        private static readonly string LogFile =
            Path.Combine(BaseFolder, "server_log.txt");

        static async Task Main(string[] args)
        {
            Directory.CreateDirectory(BaseFolder);
            Directory.CreateDirectory(ReceivedFolder);
            Directory.CreateDirectory(CompressedFolder);

            TcpListener listener = new TcpListener(IPAddress.Any, Port);
            listener.Start();

            Console.WriteLine($"Compression Server started on port {Port}");
            Console.WriteLine("Waiting for clients...");

            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();

                _ = Task.Run(() => HandleClientAsync(client));
            }
        }

        private static async Task HandleClientAsync(TcpClient client)
        {
            string clientEndPoint = client.Client.RemoteEndPoint?.ToString() ?? "Unknown Client";

            try
            {
                Console.WriteLine($"Client connected: {clientEndPoint}");
                await LogAsync($"CONNECTED | Client={clientEndPoint}");

                using NetworkStream ns = client.GetStream();

                string originalFileName = await ReadStringAsync(ns);
                long originalSize = await ReadLongAsync(ns);

                if (string.IsNullOrWhiteSpace(originalFileName))
                    throw new InvalidDataException("Invalid file name.");

                if (originalSize <= 0)
                    throw new InvalidDataException("Empty file is not allowed.");

                if (originalSize > MaxFileSize)
                    throw new InvalidDataException($"File is too large. Max allowed size is {MaxFileSize / (1024 * 1024)} MB.");

                string safeFileName = Path.GetFileName(originalFileName);

                string timeStamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
                string receivedPath = Path.Combine(ReceivedFolder, $"{timeStamp}_{safeFileName}");

                await ReceiveFileAsync(ns, receivedPath, originalSize);

                string compressedFileName = $"{Path.GetFileNameWithoutExtension(safeFileName)}.gz";
                string compressedPath = Path.Combine(CompressedFolder, $"{timeStamp}_{compressedFileName}");

                CompressFile(receivedPath, compressedPath);

                long compressedSize = new FileInfo(compressedPath).Length;
                double ratio = 100.0 - ((double)compressedSize / originalSize * 100.0);

                await SendLongAsync(ns, compressedSize);
                await SendFileAsync(ns, compressedPath);

                Console.WriteLine($"SUCCESS | {safeFileName} | Original={originalSize} bytes | Compressed={compressedSize} bytes | Ratio={ratio:F2}%");

                await LogAsync(
                    $"SUCCESS | Client={clientEndPoint} | File={safeFileName} | Original={originalSize} | Compressed={compressedSize} | Ratio={ratio:F2}%"
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR | Client={clientEndPoint} | {ex.Message}");
                await LogAsync($"ERROR | Client={clientEndPoint} | {ex.Message}");
            }
            finally
            {
                client.Close();
                Console.WriteLine($"Client disconnected: {clientEndPoint}");
                await LogAsync($"DISCONNECTED | Client={clientEndPoint}");
            }
        }

        private static async Task ReceiveFileAsync(NetworkStream ns, string savePath, long fileSize)
        {
            byte[] buffer = new byte[81920];
            long totalRead = 0;

            using FileStream fs = new FileStream(savePath, FileMode.Create, FileAccess.Write, FileShare.None);

            while (totalRead < fileSize)
            {
                int bytesToRead = (int)Math.Min(buffer.Length, fileSize - totalRead);
                int bytesRead = await ns.ReadAsync(buffer, 0, bytesToRead);

                if (bytesRead == 0)
                    throw new IOException("Connection interrupted while receiving file.");

                await fs.WriteAsync(buffer, 0, bytesRead);
                totalRead += bytesRead;
            }
        }

        private static async Task SendFileAsync(NetworkStream ns, string filePath)
        {
            byte[] buffer = new byte[81920];

            using FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);

            int bytesRead;
            while ((bytesRead = await fs.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {
                await ns.WriteAsync(buffer, 0, bytesRead);
            }

            await ns.FlushAsync();
        }

        private static void CompressFile(string inputPath, string outputPath)
        {
            using FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
            using FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
            using GZipStream gzip = new GZipStream(output, CompressionLevel.Optimal);

            input.CopyTo(gzip);
        }

        private static async Task<byte[]> ReadExactAsync(NetworkStream ns, int count)
        {
            byte[] buffer = new byte[count];
            int totalRead = 0;

            while (totalRead < count)
            {
                int read = await ns.ReadAsync(buffer, totalRead, count - totalRead);

                if (read == 0)
                    throw new IOException("Connection interrupted while reading data.");

                totalRead += read;
            }

            return buffer;
        }

        private static async Task SendLongAsync(NetworkStream ns, long value)
        {
            byte[] data = BitConverter.GetBytes(value);
            await ns.WriteAsync(data, 0, data.Length);
        }

        private static async Task<long> ReadLongAsync(NetworkStream ns)
        {
            byte[] data = await ReadExactAsync(ns, 8);
            return BitConverter.ToInt64(data, 0);
        }

        private static async Task SendStringAsync(NetworkStream ns, string value)
        {
            byte[] stringBytes = Encoding.UTF8.GetBytes(value);
            byte[] lengthBytes = BitConverter.GetBytes(stringBytes.Length);

            await ns.WriteAsync(lengthBytes, 0, lengthBytes.Length);
            await ns.WriteAsync(stringBytes, 0, stringBytes.Length);
        }

        private static async Task<string> ReadStringAsync(NetworkStream ns)
        {
            byte[] lengthBytes = await ReadExactAsync(ns, 4);
            int length = BitConverter.ToInt32(lengthBytes, 0);

            if (length <= 0 || length > 4096)
                throw new InvalidDataException("Invalid string length received.");

            byte[] stringBytes = await ReadExactAsync(ns, length);
            return Encoding.UTF8.GetString(stringBytes);
        }

        private static async Task LogAsync(string message)
        {
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}{Environment.NewLine}";
            await File.AppendAllTextAsync(LogFile, line);
        }
    }
}
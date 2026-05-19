using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CompressionClient
{
    public partial class Form1 : Form
    {
        private string selectedFilePath = "";
        private const long MaxFileSize = 200 * 1024 * 1024; 

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void btnChooseFile_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();

            ofd.Title = "Choose a file to compress";
            ofd.Filter = "All Files (*.*)|*.*";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedFilePath = ofd.FileName;
                txtFilePath.Text = selectedFilePath;

                FileInfo fi = new FileInfo(selectedFilePath);
                lblOriginalSize.Text = $"Original Size: {fi.Length} bytes";
                lblCompressedSize.Text = "Compressed Size: -";
                lblStatus.Text = "Status: File selected";
                progressBarTransfer.Value = 0;

                AddLog($"Selected file: {selectedFilePath}");
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                btnSend.Enabled = false;
                btnChooseFile.Enabled = false;
                progressBarTransfer.Value = 0;

                if (!ValidateInputs(out string serverIp, out int port))
                    return;

                FileInfo fi = new FileInfo(selectedFilePath);

                lblStatus.Text = "Status: Connecting to server...";
                AddLog("Connecting to server...");

                using TcpClient client = new TcpClient();

                await client.ConnectAsync(serverIp, port);

                using NetworkStream ns = client.GetStream();

                lblStatus.Text = "Status: Sending file...";
                AddLog("Connected. Sending file...");

                await SendStringAsync(ns, Path.GetFileName(selectedFilePath));
                await SendLongAsync(ns, fi.Length);

                await SendFileWithProgressAsync(ns, selectedFilePath, fi.Length);

                lblStatus.Text = "Status: Waiting for compressed file...";
                AddLog("File sent. Waiting for compressed file...");

                long compressedSize = await ReadLongAsync(ns);

                if (compressedSize <= 0)
                    throw new InvalidDataException("Invalid compressed file size received.");

                lblCompressedSize.Text = $"Compressed Size: {compressedSize} bytes";

                string compressedFolder = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "CompressedFiles"
                );

                Directory.CreateDirectory(compressedFolder);

                string saveFileName = Path.GetFileNameWithoutExtension(selectedFilePath) + ".gz";
                string savePath = Path.Combine(compressedFolder, saveFileName);

                await ReceiveFileWithProgressAsync(ns, savePath, compressedSize);

                lblStatus.Text = "Status: Completed successfully";
                AddLog($"Compressed file saved at: {savePath}");

                MessageBox.Show(
                    $"Compression completed successfully.\n\nSaved at:\n{savePath}",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (SocketException)
            {
                lblStatus.Text = "Status: Server not running or unreachable";
                AddLog("Error: Server not running or unreachable.");
                MessageBox.Show("Server is not running or the IP/Port is wrong.", "Connection Error");
            }
            catch (IOException ex)
            {
                lblStatus.Text = "Status: Connection interrupted";
                AddLog($"I/O Error: {ex.Message}");
                MessageBox.Show("Connection interrupted during transfer.", "Transfer Error");
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Status: Error";
                AddLog($"Error: {ex.Message}");
                MessageBox.Show(ex.Message, "Error");
            }
            finally
            {
                btnSend.Enabled = true;
                btnChooseFile.Enabled = true;
            }
        }

        private bool ValidateInputs(out string serverIp, out int port)
        {
            serverIp = txtServerIp.Text.Trim();
            port = 0;

            if (string.IsNullOrWhiteSpace(serverIp))
            {
                MessageBox.Show("Please enter server IP.");
                return false;
            }

            if (!int.TryParse(txtPort.Text.Trim(), out port) || port <= 0 || port > 65535)
            {
                MessageBox.Show("Please enter a valid port number.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(selectedFilePath) || !File.Exists(selectedFilePath))
            {
                MessageBox.Show("Please choose a valid file.");
                return false;
            }

            FileInfo fi = new FileInfo(selectedFilePath);

            if (fi.Length <= 0)
            {
                MessageBox.Show("Empty files are not allowed.");
                return false;
            }

            if (fi.Length > MaxFileSize)
            {
                MessageBox.Show($"File is too large. Maximum allowed size is {MaxFileSize / (1024 * 1024)} MB.");
                return false;
            }

            return true;
        }

        private async Task SendFileWithProgressAsync(NetworkStream ns, string filePath, long fileSize)
        {
            byte[] buffer = new byte[81920];
            long totalSent = 0;

            using FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);

            int bytesRead;
            while ((bytesRead = await fs.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {
                await ns.WriteAsync(buffer, 0, bytesRead);
                totalSent += bytesRead;

                UpdateProgress(totalSent, fileSize);
            }

            await ns.FlushAsync();
        }

        private async Task ReceiveFileWithProgressAsync(NetworkStream ns, string savePath, long fileSize)
        {
            byte[] buffer = new byte[81920];
            long totalRead = 0;

            using FileStream fs = new FileStream(savePath, FileMode.Create, FileAccess.Write, FileShare.None);

            while (totalRead < fileSize)
            {
                int bytesToRead = (int)Math.Min(buffer.Length, fileSize - totalRead);
                int bytesRead = await ns.ReadAsync(buffer, 0, bytesToRead);

                if (bytesRead == 0)
                    throw new IOException("Connection interrupted while receiving compressed file.");

                await fs.WriteAsync(buffer, 0, bytesRead);
                totalRead += bytesRead;

                UpdateProgress(totalRead, fileSize);
            }
        }

        private void UpdateProgress(long current, long total)
        {
            if (total <= 0) return;

            int percent = (int)((current * 100) / total);

            if (percent < 0) percent = 0;
            if (percent > 100) percent = 100;

            progressBarTransfer.Value = percent;
        }

        private async Task<byte[]> ReadExactAsync(NetworkStream ns, int count)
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

        private async Task SendLongAsync(NetworkStream ns, long value)
        {
            byte[] data = BitConverter.GetBytes(value);
            await ns.WriteAsync(data, 0, data.Length);
        }

        private async Task<long> ReadLongAsync(NetworkStream ns)
        {
            byte[] data = await ReadExactAsync(ns, 8);
            return BitConverter.ToInt64(data, 0);
        }

        private async Task SendStringAsync(NetworkStream ns, string value)
        {
            byte[] stringBytes = Encoding.UTF8.GetBytes(value);
            byte[] lengthBytes = BitConverter.GetBytes(stringBytes.Length);

            await ns.WriteAsync(lengthBytes, 0, lengthBytes.Length);
            await ns.WriteAsync(stringBytes, 0, stringBytes.Length);
        }

        private async Task<string> ReadStringAsync(NetworkStream ns)
        {
            byte[] lengthBytes = await ReadExactAsync(ns, 4);
            int length = BitConverter.ToInt32(lengthBytes, 0);

            if (length <= 0 || length > 4096)
                throw new InvalidDataException("Invalid string length received.");

            byte[] stringBytes = await ReadExactAsync(ns, length);
            return Encoding.UTF8.GetString(stringBytes);
        }

        private void AddLog(string message)
        {
            rtbLog.AppendText($"{DateTime.Now:HH:mm:ss} - {message}{Environment.NewLine}");
        }
    }
}
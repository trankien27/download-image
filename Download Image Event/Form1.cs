using System.Configuration;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Security.Policy;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Forms;
using Download_Image_Event.Models;
using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Enums;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Download_Image_Event
{
    public partial class Form1 : Form
    {
        string apiUrl = ConfigurationManager.AppSettings.Get("ApiUrl");
        string hashcode = ConfigurationManager.AppSettings.Get("x-client-booth");
        string token = ConfigurationManager.AppSettings.Get("Token");
        string saveImagePath = "";
        public Form1()
        {
            InitializeComponent();
            ApplySoftTheme();
            SetupDataGridView();

        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            Dictionary<int, string> boothDic = new Dictionary<int, string>();
            ProgressBarDownload.Visible = false;
            // ---- CALL 1: GET BOOTHS ----
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(apiUrl);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                // Nếu cần:
                // client.DefaultRequestHeaders.Add("x-booth-client", hashcode);

                var url = $"general/booths";
                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = JsonSerializer.Deserialize<BoothResponse>(responseContent, options);
                var booths = result.Data.Items;
                foreach (var item in booths)
                {
                    boothDic.Add(item.Id, item.Name);
                }
                // Sau khi bind DataSourcecho phép gõ
                // Sau khi bind DataSource
                boothComboBox.DropDownStyle = ComboBoxStyle.DropDown; // cho phép gõ
                boothComboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                boothComboBox.AutoCompleteSource = AutoCompleteSource.ListItems;
                boothComboBox.DataSource = new BindingSource(boothDic, null);
                boothComboBox.ValueMember = "Key";
                boothComboBox.DisplayMember = "Value";

                // Debug nhanh:
                // Console.WriteLine($"Message={result?.Message}, Items={result?.Data?.Items?.Count}");
            }

            // ---- CALL 2: GET TRANSACTIONS ----

        }
        private void SetupDataGridView()
        {
            TransactionGridView.Columns.Clear();
            TransactionGridView.AutoGenerateColumns = false;
            TransactionGridView.AllowUserToAddRows = false;
            TransactionGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // ✅ Cột checkbox
            var chk = new DataGridViewCheckBoxColumn
            {
                HeaderText = "",
                Name = "chk",
                Width = 40
            };
            TransactionGridView.Columns.Add(chk);

            // ✅ Cột TransactionId
            TransactionGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Id",
                DataPropertyName = "Id",
                Name = "Id",
                ReadOnly = true,
                Width = 150
            });

            // ✅ Cột RecordAt
            TransactionGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "RecordAt",
                DataPropertyName = "RecordAt",
                Name = "RecordAt",
                ReadOnly = true,
                Width = 150
            });

            // ✅ Cột Code
            TransactionGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Code",
                DataPropertyName = "Code",
                Name = "Code",
                ReadOnly = true,
                Width = 120
            });

            // ✅ Cột LayoutId
            TransactionGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "LayoutId",
                DataPropertyName = "LayoutListId",
                Name = "LayoutId",
                ReadOnly = true,
                Width = 120
            });

        }
        private void LoadTransactions(List<Transaction> items)
        {
            TransactionGridView.DataSource = items;
        }

        private async void searchButton_Click(object sender, EventArgs e)
        {
            var fromDate = fromDatePicker.Value;
            var toDate = toDatePicker.Value;
            int boothId = Convert.ToInt32(boothComboBox.SelectedValue);
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(apiUrl);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                client.DefaultRequestHeaders.Add("x-booth-client", hashcode);

                string fromDateIso = fromDate.ToUniversalTime().ToString("yyyy-MM-dd");
                string toDateIso = toDate.ToUniversalTime().ToString("yyyy-MM-dd");

                var url = $"general/transactions?boothId={boothId}" +
                          $"&fromDate={Uri.EscapeDataString(fromDateIso)}" +
                          $"&toDate={Uri.EscapeDataString(toDateIso)}";

                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = JsonSerializer.Deserialize<TransactionResponse>(json, options);
                var transactions = result.Data.Items;
                LoadTransactions(transactions);
                SetupDataGridView();

            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            bool allChecked = TransactionGridView.Rows.Cast<DataGridViewRow>()
                .All(r => Convert.ToBoolean(r.Cells["chk"].Value) == true);

            foreach (DataGridViewRow row in TransactionGridView.Rows)
            {
                row.Cells["chk"].Value = !allChecked; // đảo trạng thái
            }
            //countselected.Text = $"{}";
        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }
        private async Task<List<string>> GetTransactionDetail(List<string> transactionIds)
        {
            var list = new List<string>();
            foreach (var item in transactionIds)
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    var url = $"general/transactions/{item}/get-by-id";
                    var response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    var json = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var result = JsonSerializer.Deserialize<TransactionDetailResponse>(json, options);
                    if (result?.Data.StaticResources.Count() > 0)
                    {
                        var imageUrl = result.Data.StaticResources.FirstOrDefault(x => x.ContentType == "image/png" && !x.Url.Contains("_QR")).Url.ToString();
                        list.Add(imageUrl);
                    }

                }
            }
            return list;
        }
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "📂 Chọn thư mục để lưu ảnh";
                fbd.ShowNewFolderButton = true; // cho phép tạo folder mới
                fbd.RootFolder = Environment.SpecialFolder.MyComputer;

                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    string folderPath = fbd.SelectedPath;
                    guna2TextBox1.Text = folderPath; // đưa đường dẫn vào TextBox
                    saveImagePath = folderPath;
                }
            }


        }
        private async Task DownloadImagesAsync(List<string> imageUrls, string folderPath, Guna2ProgressBar progressBar)
        {
            if (imageUrls?.Any() != true) return;

            Directory.CreateDirectory(folderPath);

            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(30);

            // Cập nhật UI trên main thread
            if (progressBar.InvokeRequired)
            {
                progressBar.Invoke(() =>
                {
                    progressBar.Minimum = 0;
                    progressBar.Maximum = imageUrls.Count;
                    progressBar.Value = 0;
                });
            }
            else
            {
                progressBar.Minimum = 0;
                progressBar.Maximum = imageUrls.Count;
                progressBar.Value = 0;
            }

            var processedCount = 0;

            foreach (var url in imageUrls.Where(u => !string.IsNullOrWhiteSpace(u)))
            {
                try
                {
                    // Validate URL
                    if (!Uri.IsWellFormedUriString(url, UriKind.Absolute))
                    {
                        Console.WriteLine($"URL không hợp lệ: {url}");
                        continue;
                    }

                    var uri = new Uri(url);
                    var fileName = Path.GetFileName(uri.LocalPath);

                    // Generate filename nếu không có hoặc không hợp lệ
                    if (string.IsNullOrWhiteSpace(fileName) || fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                    {
                        var extension = Path.GetExtension(fileName);
                        if (string.IsNullOrWhiteSpace(extension))
                            extension = ".png"; // default extension

                        fileName = $"{Guid.NewGuid()}{extension}";
                    }

                    var filePath = Path.Combine(folderPath, fileName);

                    // Avoid overwriting files
                    if (File.Exists(filePath))
                    {
                        var nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                        var extension = Path.GetExtension(fileName);
                        var counter = 1;

                        do
                        {
                            fileName = $"{nameWithoutExt}_{counter}{extension}";
                            filePath = Path.Combine(folderPath, fileName);
                            counter++;
                        } while (File.Exists(filePath));
                    }

                    var bytes = await client.GetByteArrayAsync(url);
                    await File.WriteAllBytesAsync(filePath, bytes);

                    Console.WriteLine($"Đã tải: {fileName}");
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"Lỗi HTTP tải {url}: {ex.Message}");
                }
                catch (TaskCanceledException ex)
                {
                    Console.WriteLine($"Timeout tải {url}: {ex.Message}");
                }
                catch (UnauthorizedAccessException ex)
                {
                    Console.WriteLine($"Không có quyền ghi file cho {url}: {ex.Message}");
                }
                catch (DirectoryNotFoundException ex)
                {
                    Console.WriteLine($"Thư mục không tồn tại cho {url}: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi không xác định tải {url}: {ex.Message}");
                }
                finally
                {
                    processedCount++;

                    // Cập nhật progress bar trên UI thread
                    if (progressBar.InvokeRequired)
                    {
                        progressBar.Invoke(() => progressBar.Value = processedCount);
                    }
                    else
                    {
                        progressBar.Value = processedCount;
                    }
                }
            }
        }
        private async void downloadButton_Click(object sender, EventArgs e)
        {
            var selectedIds = new List<string>();
            ProgressBarDownload.Visible = true;
            foreach (DataGridViewRow row in TransactionGridView.Rows)
            {
                var isSelected = Convert.ToBoolean(row.Cells["chk"].Value);
                if (isSelected)
                {
                    string transactionId = row.Cells["Id"].Value.ToString();
                    selectedIds.Add(transactionId);
                }
            }
            selectedIds.Count();
            saveImagePath = guna2TextBox1.Text;
            var downloadUrls = await GetTransactionDetail(selectedIds);
            await DownloadImagesAsync(downloadUrls, saveImagePath, ProgressBarDownload);
            ProgressBarDownload.Visible = false;
            Process.Start("explorer.exe", saveImagePath);

        }

        private void TransactionGridView_CellFormatting_1(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (TransactionGridView.Columns[e.ColumnIndex].Name == "RecordAt" && e.Value != null)
            {
                if (DateTime.TryParse(e.Value.ToString(), out DateTime dt))
                {
                    e.Value = dt.AddHours(7).ToString("yyyy-MM-dd HH:mm:ss");
                    e.FormattingApplied = true;
                }
            }
        }

        private void aloneComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}


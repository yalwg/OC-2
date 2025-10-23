using System;
using System.ComponentModel;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace OC_2
{
    public partial class MainForm : Form
    {
        private Thread workerThread1;
        private Thread workerThread2;
        private int completedThreads;
        private int count1, count2;
        private FileService fileService;

        public MainForm()
        {
            InitializeComponent();
            fileService = new FileService();

            btnBrowse1.Click += (s, e) => BrowseFolder(txtDir1);
            btnBrowse2.Click += (s, e) => BrowseFolder(txtDir2);
            btnCompare.Click += BtnCompare_Click;
        }

        private void BrowseFolder(TextBox textBox)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Выберите каталог для сравнения";
                if (dialog.ShowDialog() == DialogResult.OK)
                    textBox.Text = dialog.SelectedPath;
            }
        }

        private void BtnCompare_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtDir1.Text) || string.IsNullOrEmpty(txtDir2.Text))
            {
                MessageBox.Show("Выберите оба каталога для сравнения.", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Directory.Exists(txtDir1.Text) || !Directory.Exists(txtDir2.Text))
            {
                MessageBox.Show("Один или оба каталога не существуют.", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Блокируем кнопку и показываем прогресс
            btnCompare.Enabled = false;
            progressBar.Visible = true;
            lblResult.Text = "Запуск потоков поиска...";
            completedThreads = 0;
            count1 = 0;
            count2 = 0;

            // Запускаем потоки асинхронно
            StartAsyncSearch();
        }

        private void StartAsyncSearch()
        {
            // Создаем и запускаем два рабочих потока
            workerThread1 = new Thread(SearchDirectory1);
            workerThread2 = new Thread(SearchDirectory2);

            workerThread1.Start(txtDir1.Text);
            workerThread2.Start(txtDir2.Text);

            lblResult.Text = "Поиск hidden файлов запущен...\n";
        }

        private void SearchDirectory1(object path)
        {
            try
            {
                string directoryPath = (string)path;

                // Обновляем статус в UI потоке
                this.Invoke(new Action(() =>
                {
                    lblResult.Text = $"Поток 1: поиск в {Path.GetFileName(directoryPath)}...";
                }));

                int count = fileService.CountHiddenFiles(directoryPath);
                count1 = count;

                this.Invoke(new Action(() =>
                {
                    lblResult.Text += $"\nПоток 1 завершен: {count} hidden файлов";
                    ThreadCompleted();
                }));
            }
            catch (Exception ex)
            {
                this.Invoke(new Action(() =>
                {
                    lblResult.Text = $"Ошибка в потоке 1: {ex.Message}";
                    ThreadCompleted();
                }));
            }
        }

        private void SearchDirectory2(object path)
        {
            try
            {
                string directoryPath = (string)path;

                // Обновляем статус в UI потоке
                this.Invoke(new Action(() =>
                {
                    lblResult.Text = $"Поток 2: поиск в {Path.GetFileName(directoryPath)}...";
                }));

                int count = fileService.CountHiddenFiles(directoryPath);
                count2 = count;

                this.Invoke(new Action(() =>
                {
                    lblResult.Text += $"\nПоток 2 завершен: {count} hidden файлов";
                    ThreadCompleted();
                }));
            }
            catch (Exception ex)
            {
                this.Invoke(new Action(() =>
                {
                    lblResult.Text = $"Ошибка в потоке 2: {ex.Message}";
                    ThreadCompleted();
                }));
            }
        }

        private void ThreadCompleted()
        {
            completedThreads++;

            // Если оба потока завершили работу
            if (completedThreads >= 2)
            {
                // Формируем финальный результат
                string result = $"КАТАЛОГ 1: {count1} hidden файлов\n";
                result += $"КАТАЛОГ 2: {count2} hidden файлов\n\n";

                if (count1 > count2)
                    result += $"В ПЕРВОМ каталоге больше Hidden файлов на {count1 - count2}";
                else if (count2 > count1)
                    result += $"ВО ВТОРОМ каталоге больше Hidden файлов на {count2 - count1}";
                else
                    result += "Количество Hidden файлов ОДИНАКОВО в обоих каталогах";

                lblResult.Text = result;
                progressBar.Visible = false;
                btnCompare.Enabled = true;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Корректно завершаем потоки при закрытии формы
            workerThread1?.Abort();
            workerThread2?.Abort();
            base.OnFormClosing(e);
        }
    }
}
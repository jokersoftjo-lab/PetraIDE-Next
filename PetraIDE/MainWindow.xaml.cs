using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Runtime.InteropServices;


namespace PetraIDE
{
    public partial class MainWindow : Window
    {
        [DllImport("PetraEngine.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr RunCode(IntPtr code);
   
        public MainWindow()
        {
            InitializeComponent();
        }

        // إنشاء محرر جديد
        TextBox CreateEditor(string text = "")
        {
            return new TextBox
            {
                Text = text,
                AcceptsReturn = true,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                FontSize = 16
            };
        }

        // 📄 ملف جديد
        private void New_Click(object sender, RoutedEventArgs e)
        {
            var editor = CreateEditor();
            var tab = new TabItem
            {
                Header = "ملف جديد",
                Content = editor
            };

            tabs.Items.Add(tab);
            tabs.SelectedItem = tab;
        }

        // 📂 فتح ملف
        private void Open_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == true)
            {
                string text = File.ReadAllText(dialog.FileName);

                var editor = CreateEditor(text);

                var tab = new TabItem
                {
                    Header = System.IO.Path.GetFileName(dialog.FileName),
                    Content = editor,
                    Tag = dialog.FileName
                };

                tabs.Items.Add(tab);
                tabs.SelectedItem = tab;
            }
        }

        // 💾 حفظ
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (tabs.SelectedItem is TabItem tab)
            {
                var editor = tab.Content as TextBox;
                string path = tab.Tag as string;

                if (string.IsNullOrEmpty(path))
                {
                    SaveFileDialog dialog = new SaveFileDialog();
                    if (dialog.ShowDialog() == true)
                    {
                        path = dialog.FileName;
                        tab.Tag = path;
                        tab.Header = System.IO.Path.GetFileName(path);
                    }
                }

                if (!string.IsNullOrEmpty(path))
                {
                    File.WriteAllText(path, editor.Text);
                    console.AppendText("تم الحفظ\n");
                }
            }
        }

        // ▶️ تشغيل
        private void Run_Click(object sender, RoutedEventArgs e)
        {
            console.Clear();

            if (tabs.SelectedItem is TabItem tab)
            {
                var editor = tab.Content as TextBox;

                // تحويل إلى UTF-8
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes(editor.Text);

                IntPtr ptr = Marshal.AllocHGlobal(bytes.Length + 1);

                Marshal.Copy(bytes, 0, ptr, bytes.Length);
                Marshal.WriteByte(ptr, bytes.Length, 0);

                // استدعاء C++
                IntPtr resultPtr = RunCode(ptr);

                // تحويل النتيجة
                string result = Marshal.PtrToStringUTF8(resultPtr);

                Marshal.FreeHGlobal(ptr);

                console.AppendText(result);
            }
        }

        // 🧠 Interpreter بسيط
        void RunPetra(string code)
        {
            var lines = code.Split('\n');

            foreach (var line in lines)
            {
                var l = line.Trim();

                if (l.StartsWith("اطبع"))
                {
                    int start = l.IndexOf("\"");
                    int end = l.LastIndexOf("\"");

                    if (start != -1 && end != -1 && end > start)
                    {
                        string text = l.Substring(start + 1, end - start - 1);
                        console.AppendText(text + "\n");
                    }
                    else
                    {
                        console.AppendText("خطأ في اطبع\n");
                    }
                }
                else if (!string.IsNullOrEmpty(l))
                {
                    console.AppendText("أمر غير معروف: " + l + "\n");
                }
            }
        }
    }
}
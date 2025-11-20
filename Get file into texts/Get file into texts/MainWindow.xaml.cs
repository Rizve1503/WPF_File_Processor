using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace Get_file_into_texts
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            // Load the XAML manually so this code-behind does not rely on generated fields
            System.Windows.Application.LoadComponent(this, new Uri("/Get file into texts;component/mainwindow.xaml", UriKind.Relative));

            var fileTypesListBoxLocal = this.FindName("fileTypesListBox") as ListBox;
            if (fileTypesListBoxLocal != null)
            {
                foreach (object item in fileTypesListBoxLocal.Items)
                {
                    fileTypesListBoxLocal.SelectedItems.Add(item);
                }
            }
        }


        private void selectFolderButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog();
            var result = dialog.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
            {
                var folderPathTb = this.FindName("folderPathTextBox") as TextBox;
                if (folderPathTb != null)
                {
                    folderPathTb.Text = dialog.SelectedPath;
                }
            }
        }

        private void selectOutputButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog { Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*", DefaultExt = ".txt" };
            if (dialog.ShowDialog() == true)
            {
                var outputFileTb = this.FindName("outputFileTextBox") as TextBox;
                if (outputFileTb != null)
                {
                    outputFileTb.Text = dialog.FileName;
                }
            }
        }

        private void processButton_Click(object sender, RoutedEventArgs e)
        {
            var folderPathTb = this.FindName("folderPathTextBox") as TextBox;
            var outputFileTb = this.FindName("outputFileTextBox") as TextBox;
            var fileTypesListBoxLocal = this.FindName("fileTypesListBox") as ListBox;

            string folderPath = folderPathTb?.Text ?? string.Empty;
            string outputFile = outputFileTb?.Text ?? string.Empty;
            List<string> fileTypes = new List<string>();
            if (fileTypesListBoxLocal != null)
            {
                fileTypes = (fileTypesListBoxLocal.SelectedItems?.Cast<ListBoxItem>() ?? Enumerable.Empty<ListBoxItem>())
                                    .Select(item => item.Content.ToString().ToLower())
                                    .ToList();
            }
            string excludePattern = @"\\bin\\|\\obj\\|\\JS\\|Migrations|Imports|Tools|Scripts|node_modules|packages";
            bool processAllFiles = fileTypes.Contains("all files");

            try
            {
                if (string.IsNullOrEmpty(folderPath) || string.IsNullOrEmpty(outputFile) || fileTypes.Count == 0)
                {
                    MessageBox.Show("Please select a folder, output file, and at least one file type.");
                    return;
                }

                var files = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories)
                    .Where(f => (processAllFiles || fileTypes.Any(ext => f.EndsWith(ext, StringComparison.OrdinalIgnoreCase))) 
                                && !Regex.IsMatch(f, excludePattern)
                                && !Path.GetFileName(f).StartsWith(".")) // Exclude hidden files
                    .ToList();
                if (File.Exists(outputFile)) File.Delete(outputFile);
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("==== Project root: " + folderPath + " ====");
                foreach (string file in files)
                {
                    sb.AppendLine(); 
                    sb.AppendLine("--------------Path:" + file.Replace(folderPath, "") + "----------------");
                    sb.AppendLine(" ``` ");
                    sb.AppendLine(); 

                    try
                    {
                        var txt = Regex.Replace(File.ReadAllText(file), "[\\t ]{2,}", " ");
                        txt = Regex.Replace(txt, "(\\r\\n){2,}", "\n");
                        txt = Regex.Replace(txt, "( \\r\\n){2,}", "\n");
                        txt = Regex.Replace(txt, "\\n \\r", "");
                        sb.Append(txt);
                        sb.AppendLine(); 
                        var logTextBoxLocal = this.FindName("logTextBox") as TextBox;
                        if (logTextBoxLocal != null)
                        {
                            logTextBoxLocal.AppendText($"{file}{Environment.NewLine}");
                        }
                        sb.AppendLine(); 
                        sb.AppendLine(" ``` ");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error processing file {file}: {ex.Message}");
                    }
                    Console.WriteLine(file); 
                }
                string output = sb.ToString();
                File.WriteAllText(outputFile, output);
                
                File.WriteAllText(outputFile, sb.ToString());
                MessageBox.Show("File processing complete!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }
    }
}
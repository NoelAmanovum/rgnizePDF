using rgnizePDF.Models;
using rgnizePDF.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace rgnizePDF.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IPdfService _pdfService;
        private bool _isSplitMode = true;
        private PdfFileInfo _splitFile;
        private bool _isSplitAllPages = true;
        private bool _isSplitByRanges = false;
        private string _pageRanges;
        private string _fileNamePrefix = "output";
        private PdfFileInfo _selectedMergeFile;
        private PageInfo _selectedPage;

        public MainViewModel()
        {
            _pdfService = new PdfService();
            
            MergeFiles = new ObservableCollection<PdfFileInfo>();
            SelectedFilePages = new ObservableCollection<PageInfo>();
            SplitPreviewPages = new ObservableCollection<PageInfo>();

            // Commands
            SwitchToSplitCommand = new RelayCommand(SwitchToSplit);
            SwitchToMergeCommand = new RelayCommand(SwitchToMerge);
            SplitPdfCommand = new RelayCommand(SplitPdf, CanSplitPdf);
            MergePdfCommand = new RelayCommand(MergePdf, CanMergePdf);
            ClearSplitFileCommand = new RelayCommand(ClearSplitFile);
            RemoveFileCommand = new RelayCommand<PdfFileInfo>(RemoveFile);
            MoveUpCommand = new RelayCommand<PdfFileInfo>(MoveUp);
            MoveDownCommand = new RelayCommand<PdfFileInfo>(MoveDown);
            MovePageUpCommand = new RelayCommand<PageInfo>(MovePageUp);
            MovePageDownCommand = new RelayCommand<PageInfo>(MovePageDown);
        }

        #region Properties

        public bool IsSplitMode
        {
            get => _isSplitMode;
            set
            {
                _isSplitMode = value;
                OnPropertyChanged();
            }
        }

        public PdfFileInfo SplitFile
        {
            get => _splitFile;
            set
            {
                _splitFile = value;
                OnPropertyChanged();
                UpdateSplitPreview();
            }
        }

        public bool IsSplitAllPages
        {
            get => _isSplitAllPages;
            set
            {
                _isSplitAllPages = value;
                OnPropertyChanged();
                UpdateSplitPreview();
            }
        }

        public bool IsSplitByRanges
        {
            get => _isSplitByRanges;
            set
            {
                _isSplitByRanges = value;
                OnPropertyChanged();
                UpdateSplitPreview();
            }
        }

        public string PageRanges
        {
            get => _pageRanges;
            set
            {
                _pageRanges = value;
                OnPropertyChanged();
                UpdateSplitPreview();
            }
        }

        public string FileNamePrefix
        {
            get => _fileNamePrefix;
            set
            {
                _fileNamePrefix = value;
                OnPropertyChanged();
                UpdateSplitPreview();
            }
        }

        public ObservableCollection<PdfFileInfo> MergeFiles { get; }
        public ObservableCollection<PageInfo> SelectedFilePages { get; }
        public ObservableCollection<PageInfo> SplitPreviewPages { get; }

        public PdfFileInfo SelectedMergeFile
        {
            get => _selectedMergeFile;
            set
            {
                _selectedMergeFile = value;
                OnPropertyChanged();
                UpdateSelectedFilePages();
            }
        }

        public PageInfo SelectedPage
        {
            get => _selectedPage;
            set
            {
                _selectedPage = value;
                OnPropertyChanged();
            }
        }

        #endregion

        #region Commands

        public ICommand SwitchToSplitCommand { get; }
        public ICommand SwitchToMergeCommand { get; }
        public ICommand SplitPdfCommand { get; }
        public ICommand MergePdfCommand { get; }
        public ICommand ClearSplitFileCommand { get; }
        public ICommand RemoveFileCommand { get; }
        public ICommand MoveUpCommand { get; }
        public ICommand MoveDownCommand { get; }
        public ICommand MovePageUpCommand { get; }
        public ICommand MovePageDownCommand { get; }

        #endregion

        #region Methods

        private void SwitchToSplit()
        {
            IsSplitMode = true;
        }

        private void SwitchToMerge()
        {
            IsSplitMode = false;
        }

        public void LoadSplitFile(string filePath)
        {
            try
            {
                var fileInfo = _pdfService.GetPdfInfo(filePath);
                SplitFile = fileInfo;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading PDF: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void AddMergeFile(string filePath)
        {
            try
            {
                // Check if file already exists
                if (MergeFiles.Any(f => f.FilePath.Equals(filePath, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("This file has already been added.", "Duplicate File", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var fileInfo = _pdfService.GetPdfInfo(filePath);
                MergeFiles.Add(fileInfo);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading PDF: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearSplitFile()
        {
            SplitFile = null;
            SplitPreviewPages.Clear();
        }

        private void RemoveFile(PdfFileInfo file)
        {
            MergeFiles.Remove(file);
            if (SelectedMergeFile == file)
            {
                SelectedMergeFile = null;
            }
        }

        private void MoveUp(PdfFileInfo file)
        {
            int index = MergeFiles.IndexOf(file);
            if (index > 0)
            {
                MergeFiles.Move(index, index - 1);
            }
        }

        private void MoveDown(PdfFileInfo file)
        {
            int index = MergeFiles.IndexOf(file);
            if (index < MergeFiles.Count - 1)
            {
                MergeFiles.Move(index, index + 1);
            }
        }

        private void MovePageUp(PageInfo page)
        {
            int index = SelectedFilePages.IndexOf(page);
            if (index > 0)
            {
                SelectedFilePages.Move(index, index - 1);
                UpdatePageNumbers();
            }
        }

        private void MovePageDown(PageInfo page)
        {
            int index = SelectedFilePages.IndexOf(page);
            if (index < SelectedFilePages.Count - 1)
            {
                SelectedFilePages.Move(index, index + 1);
                UpdatePageNumbers();
            }
        }

        private void UpdatePageNumbers()
        {
            for (int i = 0; i < SelectedFilePages.Count; i++)
            {
                SelectedFilePages[i].DisplayOrder = i + 1;
            }
        }

        private void UpdateSelectedFilePages()
        {
            SelectedFilePages.Clear();

            if (SelectedMergeFile != null)
            {
                for (int i = 1; i <= SelectedMergeFile.PageCount; i++)
                {
                    SelectedFilePages.Add(new PageInfo
                    {
                        PageNumber = i,
                        DisplayOrder = i,
                        SourceFileName = SelectedMergeFile.Name
                    });
                }
            }
        }

        private void UpdateSplitPreview()
        {
            SplitPreviewPages.Clear();

            if (SplitFile == null) return;

            if (IsSplitAllPages)
            {
                for (int i = 1; i <= SplitFile.PageCount; i++)
                {
                    SplitPreviewPages.Add(new PageInfo
                    {
                        PageNumber = i,
                        OutputFileName = $"{FileNamePrefix}_{i}.pdf"
                    });
                }
            }
            else if (IsSplitByRanges && !string.IsNullOrWhiteSpace(PageRanges))
            {
                try
                {
                    var ranges = _pdfService.ParsePageRanges(PageRanges, SplitFile.PageCount);
                    int fileNumber = 1;
                    foreach (var range in ranges)
                    {
                        SplitPreviewPages.Add(new PageInfo
                        {
                            PageNumber = range.Start,
                            OutputFileName = $"{FileNamePrefix}_{fileNumber}.pdf (Pages {range.Start}-{range.End})"
                        });
                        fileNumber++;
                    }
                }
                catch
                {
                    // Invalid range format - show nothing
                }
            }
        }

        private bool CanSplitPdf()
        {
            if (SplitFile == null) return false;
            if (string.IsNullOrWhiteSpace(FileNamePrefix)) return false;
            if (IsSplitByRanges && string.IsNullOrWhiteSpace(PageRanges)) return false;
            return true;
        }

        private void SplitPdf()
        {
            try
            {
                var saveDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Title = "Select Output Folder",
                    FileName = "Select Folder",
                    Filter = "Folder Selection|*.folder",
                    CheckFileExists = false
                };

                if (saveDialog.ShowDialog() != true)
                    return;

                string outputFolder = System.IO.Path.GetDirectoryName(saveDialog.FileName);

                if (IsSplitAllPages)
                {
                    _pdfService.SplitPdfAllPages(SplitFile.FilePath, outputFolder, FileNamePrefix);
                    MessageBox.Show($"PDF split successfully! Files saved to:\n{outputFolder}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else if (IsSplitByRanges)
                {
                    var ranges = _pdfService.ParsePageRanges(PageRanges, SplitFile.PageCount);
                    _pdfService.SplitPdfByRanges(SplitFile.FilePath, outputFolder, FileNamePrefix, ranges);
                    MessageBox.Show($"PDF split successfully! Files saved to:\n{outputFolder}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error splitting PDF: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanMergePdf()
        {
            return MergeFiles.Count >= 2;
        }

        private void MergePdf()
        {
            try
            {
                var saveDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "PDF Files (*.pdf)|*.pdf",
                    Title = "Save Merged PDF",
                    FileName = "merged.pdf"
                };

                if (saveDialog.ShowDialog() != true)
                    return;

                // Build the merge list with page reordering if applicable
                var mergeList = MergeFiles.Select(file =>
                {
                    if (file == SelectedMergeFile && SelectedFilePages.Count > 0)
                    {
                        // Use custom page order
                        var pageOrder = SelectedFilePages.Select(p => p.PageNumber).ToList();
                        return (file.FilePath, pageOrder);
                    }
                    else
                    {
                        // Use default order (all pages)
                        return (file.FilePath, (System.Collections.Generic.List<int>)null);
                    }
                }).ToList();

                _pdfService.MergePdfs(mergeList, saveDialog.FileName);
                MessageBox.Show($"PDFs merged successfully!\nSaved to: {saveDialog.FileName}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error merging PDFs: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }

    // Simple RelayCommand implementation
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute();
        public void Execute(object parameter) => _execute();
    }

    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        private readonly Func<T, bool> _canExecute;

        public RelayCommand(Action<T> execute, Func<T, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute((T)parameter);
        public void Execute(object parameter) => _execute((T)parameter);
    }
}

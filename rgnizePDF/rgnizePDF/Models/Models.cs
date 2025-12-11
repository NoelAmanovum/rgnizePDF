using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace rgnizePDF.Models
{
    public class PdfFileInfo : INotifyPropertyChanged
    {
        private int _pageCount;

        public string FilePath { get; set; }
        public string Name { get; set; }
        
        public int PageCount
        {
            get => _pageCount;
            set
            {
                _pageCount = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class PageInfo : INotifyPropertyChanged
    {
        private int _pageNumber;
        private int _displayOrder;
        private string _outputFileName;
        private string _sourceFileName;

        public int PageNumber
        {
            get => _pageNumber;
            set
            {
                _pageNumber = value;
                OnPropertyChanged();
            }
        }

        public int DisplayOrder
        {
            get => _displayOrder;
            set
            {
                _displayOrder = value;
                OnPropertyChanged();
            }
        }

        public string OutputFileName
        {
            get => _outputFileName;
            set
            {
                _outputFileName = value;
                OnPropertyChanged();
            }
        }

        public string SourceFileName
        {
            get => _sourceFileName;
            set
            {
                _sourceFileName = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class PageRange
    {
        public int Start { get; set; }
        public int End { get; set; }
    }
}

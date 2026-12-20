using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using Microsoft.VisualStudio.Shell;

namespace Refresher
{
    [ComVisible(true)]
	[Guid("A243AFCC-64E6-4B46-A3F7-CD9D130CAF72")]
    public class WpfOptionsPage : UIElementDialogPage, INotifyPropertyChanged
    {
        private bool _enableLogging = false;
        private int _numLogFiles = 5;

        public bool EnableLogging
        {
            get => _enableLogging;
            set
            {
                if (_enableLogging != value)
                {
                    _enableLogging = value;
                    OnPropertyChanged(nameof(EnableLogging));
                }
            }
        }

        public int NumLogFiles
        {
            get => _numLogFiles;
            set
            {
                if (_numLogFiles != value)
                {
                    _numLogFiles = value;
                    OnPropertyChanged(nameof(NumLogFiles));
                }
            }
        }

        // Return your WPF UserControl here
        protected override UIElement Child => new OptionsControl { DataContext = this };

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

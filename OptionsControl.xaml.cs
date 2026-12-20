using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Text.RegularExpressions;

namespace Refresher
{
	/// <summary>
	/// Interaction logic for OptionsControl.xaml
	/// </summary>
	public partial class OptionsControl : UserControl
	{
		public OptionsControl()
		{
			InitializeComponent();
		}

        private static readonly Regex _regexDigits = new Regex("[^0-9]+");

		private void IsTextAllowed(object sender, TextCompositionEventArgs e)
        {
            if (_regexDigits.IsMatch(e.Text))
			{
				e.Handled = true;
			}
        }
	}
}

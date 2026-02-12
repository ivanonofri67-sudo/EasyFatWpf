using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace EasyFatWpf
{
    /// <summary>
    /// Logica di interazione per Window1.xaml
    /// </summary>
   
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            //Regex regex = new("^[-+]?[0-9]*[.,]?[0-9]+$");
            Regex regex = new("^[0-9]+[.,]$");
            e.Handled = !regex.IsMatch(e.Text);
        }
    }
    
}

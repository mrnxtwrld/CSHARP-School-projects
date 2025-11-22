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

namespace Smart_Parcel_Tracker
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CombineParcel_Click(object sender, RoutedEventArgs e)
        {

        }

        private void ProcessDynamic_Click(object sender, RoutedEventArgs e)
        {
            //declare a dynamic variable to allow flexiable typing
            dynamic info = DynamicInput.Text;
            //show the initial type and view
            OutputBox.Text = $"Original type: {info.GetType().Name}, value: {info}\n";

            //try to treat the input as an integer (e.g. weight)
            if (int.TryParse(info.ToString(), out int weight))
            {
                info = weight + 5; //add 5kg to simulate processing
                OutputBox.Text += $"Uploaded weight (+5kg) : {info}";
            }
            else
            {
                //treat it as text note if y
            }

        }

        private void GenerateSummary_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}

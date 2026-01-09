using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace DiscordUWP
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class parametres : Page
    {
        public parametres()
        {
            this.InitializeComponent();
        }

        public void Go_login(object sender, RoutedEventArgs e) {
            Frame.Navigate(typeof(login));
        }

        private void ChangeColorCB(object sender, SelectionChangedEventArgs e)
        {
            string color = (string)combobox.SelectedItem;
            //RECT_rectangle.Fill = color switch
            //{
            //    "Rouge" => new SolidColorBrush(Windows.UI.Colors.Red),
            //    "Vert" => new SolidColorBrush(Windows.UI.Colors.Green),
            //    "Bleu" => new SolidColorBrush(Windows.UI.Colors.Blue),
            //    "Jaune" => new SolidColorBrush(Windows.UI.Colors.Yellow)
            //};
            switch (color)
            {
                case "Rouge":
                    stackp.BorderBrush = new SolidColorBrush(Windows.UI.Colors.Red);
                    break;
                case "Bleu":
                    stackp.BorderBrush = new SolidColorBrush(Windows.UI.Colors.Blue);
                    break;
                case "Vert":
                    stackp.BorderBrush = new SolidColorBrush(Windows.UI.Colors.Green);
                    break;
                case "Jaune":
                    stackp.BorderBrush = new SolidColorBrush(Windows.UI.Colors.Yellow);
                    break;
                case "Rose":
                    stackp.BorderBrush = new SolidColorBrush(Windows.UI.Colors.DeepPink);
                    break;
                default:
                    stackp.BorderBrush = new SolidColorBrush(Windows.UI.Colors.Blue);
                    break;
            }


        }

        private void Go_mainn(object sender, RoutedEventArgs e)
        {
            Utility.GoMain(Frame);
        }

    }
}

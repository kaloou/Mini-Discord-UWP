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

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace DiscordUWP
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
        }

        private void micro_toggle(object sender, RoutedEventArgs e)
        {
            if ((bool)micro.IsChecked) {
                micro.BorderBrush = new SolidColorBrush(Windows.UI.Colors.Red);

            }
        }
        private void param_click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(parametres));
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            if (e.Parameter is string name)
            {
                usernamee.Text = name;
            }

            base.OnNavigatedTo(e);
        }
    }
}

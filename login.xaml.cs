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
    public sealed partial class login : Page
    {
        public login()
        {
            this.InitializeComponent();
        }

        public async void try_log(object sender, RoutedEventArgs e)
        {
            if (mdp.Text == "1234")
            {
                send.IsEnabled = false;
                ContentDialog dialog = new ContentDialog
                {
                    Title = "Félicitation",
                    Content = "Bonjour " + username.Text,
                    CloseButtonText = "Fermer"
                };
                await dialog.ShowAsync();
                Frame.Navigate(typeof(MainPage), username.Text);
            }
            else
            {
                ContentDialog dialog = new ContentDialog
                {
                    Title = "[ERREUR]",
                    Content = "Connexion incorrect",
                    CloseButtonText = "Fermer"
                };
                await dialog.ShowAsync();
            }
            //namee.text = username.ToString();
            
        }
        public void Go_main(object sender, RoutedEventArgs e)
        {
            Utility.GoMain(Frame);
        }
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Xaml.Controls;

namespace DiscordUWP
{
    public static class Utility
    {
        public static void GoMain(Frame frame)
        {
            frame.Navigate(typeof(MainPage));
        }
    }
}

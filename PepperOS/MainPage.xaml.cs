using Microsoft.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;
using Windows.UI.Xaml.Controls;

namespace PepperOS
{
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
        }

        private void webView_CoreWebView2Initialized(WebView2 sender, CoreWebView2InitializedEventArgs args)
        {
            if (args.Exception != null)
            {
                webView.Visibility = Windows.UI.Xaml.Visibility.Collapsed;
                errorText.Visibility = Windows.UI.Xaml.Visibility.Visible;
            }
        }
    }
}

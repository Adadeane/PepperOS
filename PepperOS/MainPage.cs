using System;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace PepperOS
{
    public sealed class MainPage : Page
    {
        private WebView2 webView;
        private TextBlock errorText;

        public MainPage()
        {
            var grid = new Grid();

            webView = new WebView2();
            webView.Source = new Uri("https://os.evilwizardco.com");
            webView.HorizontalAlignment = HorizontalAlignment.Stretch;
            webView.VerticalAlignment = VerticalAlignment.Stretch;
            webView.CoreWebView2Initialized += WebView_CoreWebView2Initialized;
            grid.Children.Add(webView);

            errorText = new TextBlock();
            errorText.Text = "PepperOS could not start the browser engine. Check the connection and relaunch.";
            errorText.TextWrapping = TextWrapping.Wrap;
            errorText.HorizontalAlignment = HorizontalAlignment.Center;
            errorText.VerticalAlignment = VerticalAlignment.Center;
            errorText.FontSize = 28;
            errorText.Visibility = Visibility.Collapsed;
            grid.Children.Add(errorText);

            this.Content = grid;
        }

        private void WebView_CoreWebView2Initialized(WebView2 sender, CoreWebView2InitializedEventArgs args)
        {
            if (args.Exception != null)
            {
                webView.Visibility = Visibility.Collapsed;
                errorText.Visibility = Visibility.Visible;
            }
        }
    }
}

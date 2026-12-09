// Legacy UWP WebView (Windows.UI.Xaml.Controls.WebView, EdgeHTML).
// WebView2 is not supported on Xbox
// (https://learn.microsoft.com/en-us/windows/uwp/apps-for-xbox/application-architecture),
// and the WebView2 shell crashed on launch on the Xbox One S (splash, then
// silent close, no error code). This is the Xbox-supported path for a thin
// website-hosting shell. Risk: old Edge may not run the site's modern JS or
// Gamepad API the way WebView2 does.

using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace PepperOS
{
    public sealed class MainPage : Page
    {
        private WebView webView;
        private TextBlock errorText;

        public MainPage()
        {
            var grid = new Grid();

            webView = new WebView();
            webView.Source = new Uri("https://os.evilwizardco.com");
            webView.HorizontalAlignment = HorizontalAlignment.Stretch;
            webView.VerticalAlignment = VerticalAlignment.Stretch;
            webView.NavigationFailed += WebView_NavigationFailed;
            grid.Children.Add(webView);

            errorText = new TextBlock();
            errorText.Text = "PepperOS could not load the site. Check the connection and relaunch.";
            errorText.TextWrapping = TextWrapping.Wrap;
            errorText.HorizontalAlignment = HorizontalAlignment.Center;
            errorText.VerticalAlignment = VerticalAlignment.Center;
            errorText.FontSize = 28;
            errorText.Visibility = Visibility.Collapsed;
            grid.Children.Add(errorText);

            this.Content = grid;
        }

        private void WebView_NavigationFailed(object sender, WebViewNavigationFailedEventArgs e)
        {
            webView.Visibility = Visibility.Collapsed;
            errorText.Visibility = Visibility.Visible;
        }
    }
}

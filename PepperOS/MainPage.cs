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
            try
            {
                StartupLog.Write("MainPage ctor start");
                var grid = new Grid();

                webView = new WebView();
                StartupLog.Write("MainPage WebView created");
                webView.Source = new Uri("https://os.evilwizardco.com");
                StartupLog.Write("MainPage WebView Source set");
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
                StartupLog.Write("MainPage Content set");
            }
            catch (Exception ex)
            {
                StartupLog.WriteException("MainPage ctor", ex);
                throw;
            }
        }

        private void WebView_NavigationFailed(object sender, WebViewNavigationFailedEventArgs e)
        {
            StartupLog.Write("MainPage WebView NavigationFailed Uri=" + e.Uri + " WebErrorStatus=" + e.WebErrorStatus);
            webView.Visibility = Visibility.Collapsed;
            errorText.Visibility = Visibility.Visible;
        }
    }
}

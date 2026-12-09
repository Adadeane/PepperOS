using System;
using Microsoft.UI.Xaml.Controls;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;

namespace PepperOS
{
    public sealed class App : Application
    {
        public App()
        {
            // Hook the crash handler FIRST, before anything else can fail.
            this.UnhandledException += OnUnhandledException;
            StartupLog.Write("App ctor start");
            try
            {
                this.Resources.MergedDictionaries.Add(new XamlControlsResources());
                StartupLog.Write("App ctor XamlControlsResources added");
            }
            catch (Exception ex)
            {
                StartupLog.WriteException("App ctor XamlControlsResources", ex);
            }
            StartupLog.Write("App ctor done");
            this.Suspending += OnSuspending;
        }

        private void OnUnhandledException(object sender, Windows.UI.Xaml.UnhandledExceptionEventArgs e)
        {
            StartupLog.WriteException("UnhandledException", e.Exception);
        }

        static void Main(string[] args)
        {
            Application.Start((p) => new App());
        }

        protected override void OnLaunched(LaunchActivatedEventArgs e)
        {
            try
            {
                StartupLog.Write("OnLaunched start PrelaunchActivated=" + e.PrelaunchActivated);
                Frame rootFrame = Window.Current.Content as Frame;

                if (rootFrame == null)
                {
                    rootFrame = new Frame();
                    rootFrame.NavigationFailed += OnNavigationFailed;
                    Window.Current.Content = rootFrame;
                    StartupLog.Write("OnLaunched frame created");
                }
                else
                {
                    StartupLog.Write("OnLaunched frame reused");
                }

                if (e.PrelaunchActivated == false)
                {
                    if (rootFrame.Content == null)
                    {
                        rootFrame.Navigate(typeof(MainPage), e.Arguments);
                        StartupLog.Write("OnLaunched Navigate called");
                    }
                    else
                    {
                        StartupLog.Write("OnLaunched frame content already present");
                    }
                    Window.Current.Activate();
                    StartupLog.Write("OnLaunched window activated");
                }
                else
                {
                    StartupLog.Write("OnLaunched prelaunch, skipping activate");
                }

                StartupLog.Write("OnLaunched entering fullscreen");
                ApplicationView.GetForCurrentView().TryEnterFullScreenMode();
                StartupLog.Write("OnLaunched fullscreen attempted");
            }
            catch (Exception ex)
            {
                StartupLog.WriteException("OnLaunched", ex);
                throw;
            }
        }

        void OnNavigationFailed(object sender, NavigationFailedEventArgs e)
        {
            throw new Exception("Failed to load Page " + e.SourcePageType.FullName);
        }

        private void OnSuspending(object sender, SuspendingEventArgs e)
        {
            var deferral = e.SuspendingOperation.GetDeferral();
            deferral.Complete();
        }
    }
}

using System;
using System.Reflection;
using System.Windows;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsPresentation;
using System.Windows.Input;

namespace LocalisationApp
{
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
            InitMap();
        }

        // `InitializeComponent` and `MainMap` are provided by the XAML-generated partial class.

        private void InitMap()
        {
            // If a GMAP_API_KEY is set in the environment (or loaded from .env), try to apply it to the Google provider.
            var gmapApiKey = Environment.GetEnvironmentVariable("GMAP_API_KEY");
            if (!string.IsNullOrEmpty(gmapApiKey))
            {
                try
                {
                    var provider = GMapProviders.GoogleMap;
                    // Try common property/field names via reflection to set the API key if the provider supports it.
                    var pinfo = provider.GetType().GetProperty("ApiKey", BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                                ?? provider.GetType().GetProperty("ClientKey", BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
                    if (pinfo != null && pinfo.CanWrite)
                    {
                        pinfo.SetValue(provider, gmapApiKey);
                    }
                    else
                    {
                        var finfo = provider.GetType().GetField("ApiKey", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
                                ?? provider.GetType().GetField("clientKey", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
                        if (finfo != null)
                            finfo.SetValue(provider, gmapApiKey);
                    }
                }
                catch
                {
                    // Ignore failures to set the key; provider may not require it or may expose another API.
                }
            }

            MainMap.MapProvider = GMapProviders.GoogleMap;
            GMaps.Instance.Mode = AccessMode.ServerAndCache;
            MainMap.Position = new PointLatLng(48.8584, 2.2945);
            MainMap.MinZoom = 2;
            MainMap.MaxZoom = 18;
            MainMap.Zoom = 12;
            MainMap.ShowCenter = false;
            MainMap.CanDragMap = true;
            MainMap.DragButton = MouseButton.Left;

            var marker = new GMapMarker(new PointLatLng(48.8584, 2.2945))
            {
                Shape = new System.Windows.Shapes.Ellipse
                {
                    Width = 10,
                    Height = 10,
                    Stroke = System.Windows.Media.Brushes.Red,
                    StrokeThickness = 2,
                    Fill = System.Windows.Media.Brushes.Yellow
                }
            };

            MainMap.Markers.Add(marker);
        }
    }
}

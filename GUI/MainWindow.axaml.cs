using System;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using Image = SixLabors.ImageSharp.Image;

namespace GUI
{
    public partial class MainWindow : Window
    {
        private Image<Rgba32>? drawingImage;

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void OnLoadClick(object? sender, RoutedEventArgs e)
        {
            var files = await this.StorageProvider.OpenFilePickerAsync(
                new Avalonia.Platform.Storage.FilePickerOpenOptions
                {
                    Title = "Wybierz obraz",
                    AllowMultiple = false
                });

            if (files.Count == 0)
                return;

            var path = files[0].Path.LocalPath;

            drawingImage = Image.Load<Rgba32>(path);

            using var stream = File.OpenRead(path);
            MainImage.Source = new Bitmap(stream);
        }

        private async void OnProcessClick(object? sender, RoutedEventArgs e)
        {
            if (drawingImage == null)
                return;

            var processor = new ImageProcessor();

            var results = processor.ApplyAllFiltersParallel(drawingImage);

            Result1.Source = Convert(results[0]);
            Result2.Source = Convert(results[1]);
            Result3.Source = Convert(results[2]);
            Result4.Source = Convert(results[3]);
        }

        private Bitmap Convert(Image<Rgba32> img)
        {
            using var ms = new MemoryStream();
            img.SaveAsPng(ms);
            ms.Seek(0, SeekOrigin.Begin);
            return new Bitmap(ms);
        }
    }
}
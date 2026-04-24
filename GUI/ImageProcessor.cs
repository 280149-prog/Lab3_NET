using System;
using System.Threading.Tasks;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace GUI;

public class ImageProcessor
{
    public Image<Rgba32>[] ApplyAllFiltersParallel(Image<Rgba32> source)
    {
        Image<Rgba32>[] results = new Image<Rgba32>[4];

        Parallel.Invoke(
            () => results[0] = ApplyNegative(source.Clone()),
            () => results[1] = ApplyGrayscale(source.Clone()),
            () => results[2] = ApplyThreshold(source.Clone()),
            () => results[3] = ApplyMirror(source.Clone())
        );

        return results;
    }

    private Image<Rgba32> ApplyNegative(Image<Rgba32> source)
    {
        for (int i = 0; i < source.Height; i++)
        {
            for (int j = 0; j < source.Width; j++)
            {
                    var c = source[i,j];
                    
                    source[i,j] = new Rgba32((byte)(255 - c.R), (byte)(255 - c.G), (byte)(255 - c.B),c.A);
            }
        }
        return source;
    }

    private Image<Rgba32> ApplyGrayscale(Image<Rgba32> source)
    {
        for (int i = 0; i<source.Height; i++)
        {
            for (int j = 0; j < source.Width; j++)
            {
                var c = source[i,j];
                var gray = (byte)Math.Round(0.299F * c.R + 0.587 * c.G + 0.114 * c.B);
                
                source[i,j] = new Rgba32(gray, gray, gray);
            }
            
        }
        return source;
    }
    private Image<Rgba32> ApplyThreshold(Image<Rgba32> source)
    {
        for (int i = 0; i<source.Height; i++)
        {
            for (int j = 0; j < source.Width; j++)
            {
                var c = source[i,j];
                int gray = (c.R + c.G + c.B) / 3;

                source[i, j] = gray > 128 ? new Rgba32(255, 255, 255) : new Rgba32(0, 0, 0);
            }
            
        }
        return source;
    }
    private Image<Rgba32> ApplyMirror(Image<Rgba32> source)
    {
        Image<Rgba32> result = new Image<Rgba32>(source.Width, source.Height);
    
        for (int i = 0; i < source.Height; i++)
        {
            for (int j = 0; j < source.Width; j++)
            {
                result[i,j] = source[source.Width - 1 - i, j];
            }
        }

        return result;
    }
}
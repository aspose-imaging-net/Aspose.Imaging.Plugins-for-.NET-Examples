// imaging/animation-maker
// Canonical: https://products.aspose.net/imaging/animation-maker/
// Package: Aspose.Imaging 24.12.0
// Pattern: Create GIF animation from programmatic frames
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Gif.Blocks;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;
using System;
using System.IO;

string outputDir = "output";
Directory.CreateDirectory(outputDir);
string outputPath = Path.Combine(outputDir, "animation.gif");

ushort width = 100;
ushort height = 100;
int pixelCount = width * height;

// Create animated GIF with 3 solid-color frames
using (var gifImage = (GifImage)Image.Create(
    new GifOptions { Source = new StreamSource(new MemoryStream()) },
    width, height))
{
    Color[] colors = new[] { Color.Red, Color.Green, Color.Blue };
    foreach (var color in colors)
    {
        var frame = new GifFrameBlock(width, height);
        var pixels = new Color[pixelCount];
        Array.Fill(pixels, color);
        frame.SavePixels(frame.Bounds, pixels);
        gifImage.AddPage(frame);
    }

    gifImage.Save(outputPath);
}

bool hasOutput = File.Exists(outputPath) && new FileInfo(outputPath).Length > 0;
Console.WriteLine($"Example: imaging-animation-maker");
Console.WriteLine($"Animated GIF created: {outputPath} (exists={hasOutput}, {(hasOutput ? new FileInfo(outputPath).Length : 0)} bytes)");

// imaging/image-deskew
// Canonical: https://products.aspose.net/imaging/image-deskew/
// Package: Aspose.Imaging 24.12.0
// Pattern: RasterImage.NormalizeAngle() for deskew
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;
using System;
using System.IO;

string outputDir = "output";
Directory.CreateDirectory(outputDir);
string outputPath = Path.Combine(outputDir, "deskewed.bmp");

int width = 200;
int height = 200;

// Create a sample raster image programmatically
using (var image = (RasterImage)Image.Create(
    new BmpOptions { Source = new StreamSource(new MemoryStream()), BitsPerPixel = 24 },
    width, height))
{
    // Draw some content to make deskew meaningful
    for (int y = 0; y < height; y++)
    {
        for (int x = 0; x < width; x++)
        {
            // Create a diagonal line pattern
            image.SetPixel(x, y, (x + y) % 20 < 2 ? Color.Black : Color.White);
        }
    }

    // Apply deskew (NormalizeAngle) — straightens skewed scanned images
    image.NormalizeAngle(false, Color.White);

    image.Save(outputPath, new BmpOptions { BitsPerPixel = 24 });
}

bool hasOutput = File.Exists(outputPath) && new FileInfo(outputPath).Length > 0;
Console.WriteLine($"Example: imaging-image-deskew");
Console.WriteLine($"Deskewed image: {outputPath} (exists={hasOutput}, {(hasOutput ? new FileInfo(outputPath).Length : 0)} bytes)");

using ImageMagick;

class HeicToJpgConverter
{
    static void Main(string[] args)
    {
        // ✅ Set your input folder path here
        string inputFolder = @"C:\Users\Pranav\OneDrive\Documents\Images";

        // Output folder — creates a "converted" subfolder automatically
        string outputFolder = Path.Combine(inputFolder, "converted");
        Directory.CreateDirectory(outputFolder);

        var heicFiles = Directory.GetFiles(inputFolder, "*.heic", SearchOption.TopDirectoryOnly)
                                 .Concat(Directory.GetFiles(inputFolder, "*.HEIC", SearchOption.TopDirectoryOnly))
                                 .ToArray();

        if (heicFiles.Length == 0)
        {
            Console.WriteLine("No HEIC files found in the specified folder.");
            return;
        }

        Console.WriteLine($"Found {heicFiles.Length} HEIC file(s). Starting conversion...\n");

        int success = 0, failed = 0;

        foreach (var filePath in heicFiles)
        {
            string fileName = Path.GetFileNameWithoutExtension(filePath);
            string outputPath = Path.Combine(outputFolder, fileName + ".jpg");

            try
            {
                using var image = new MagickImage(filePath);

                // ✅ Preserve full resolution — no downscaling
                image.Format = MagickFormat.Jpg;

                // ✅ Quality 100 = maximum quality, no compression loss
                image.Quality = 100;

                // ✅ Strip metadata if you want smaller file size (comment out to keep EXIF)
                // image.Strip();

                // ✅ Preserve color profile / color space
                image.ColorSpace = ColorSpace.sRGB;

                image.Write(outputPath);

                Console.WriteLine($"✔ Converted: {fileName}.heic → {fileName}.jpg");
                success++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✘ Failed: {fileName}.heic — {ex.Message}");
                failed++;
            }
        }

        Console.WriteLine($"\nDone! ✅ {success} converted, ❌ {failed} failed.");
        Console.WriteLine($"Output saved to: {outputFolder}");
    }
}
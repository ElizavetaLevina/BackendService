namespace BackendService.BLL.Helpers;

public static class ImageSignatureHelper
{
    /// <summary>
    /// Проверяет, что содержимое файла является изображением, по сигнатурам форматов
    /// </summary>
    private static readonly byte[][] Signatures =
    [
        [0xFF, 0xD8, 0xFF],                                    // JPEG
        [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A],      // PNG
        [0x47, 0x49, 0x46, 0x38],                              // GIF ("GIF8")
        [0x42, 0x4D],                                          // BMP ("BM")
        [0x49, 0x49, 0x2A, 0x00],                              // TIFF
    ];


    /// <summary>
    /// Проверяет, что начало файла совпадает с сигнатурой известного формата изображения
    /// </summary>
    public static bool IsImage(byte[] data)
    {
        if (data.Length < 4) return false;

        if (data.Length >= 12 &&
            data[0] == 0x52 && data[1] == 0x49 && data[2] == 0x46 && data[3] == 0x46 &&   // "RIFF"
            data[8] == 0x57 && data[9] == 0x45 && data[10] == 0x42 && data[11] == 0x50)   // "WEBP"
            return true;

        foreach (var signature in Signatures)
        {
            if (data.Length >= signature.Length && data.AsSpan(0, signature.Length).SequenceEqual(signature))
                return true;
        }

        return false;
    }
}

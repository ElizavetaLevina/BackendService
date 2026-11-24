using BackendService.BLL.Helpers;

namespace BackendService.Tests.Helpers
{
    public class ImageSignatureHelperTests
    {
        [Fact]
        public void IsImage_JpegBytes_ReturnsTrue()
        {
            var jpeg = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10 };
            Assert.True(ImageSignatureHelper.IsImage(jpeg));
        }

        [Fact]
        public void IsImage_PngBytes_ReturnsTrue()
        {
            var png = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00 };
            Assert.True(ImageSignatureHelper.IsImage(png));
        }

        [Fact]
        public void IsImage_GifBytes_ReturnsTrue()
        {
            var gif = new byte[] { 0x47, 0x49, 0x46, 0x38, 0x39, 0x61 };
            Assert.True(ImageSignatureHelper.IsImage(gif));
        }

        [Fact]
        public void IsImage_BmpBytes_ReturnsTrue()
        {
            var bmp = new byte[] { 0x42, 0x4D, 0x36, 0x00 };
            Assert.True(ImageSignatureHelper.IsImage(bmp));
        }

        [Fact]
        public void IsImage_TiffBytes_ReturnsTrue()
        {
            var tiff = new byte[] { 0x49, 0x49, 0x2A, 0x00, 0x10 };
            Assert.True(ImageSignatureHelper.IsImage(tiff));
        }

        [Fact]
        public void IsImage_WebpBytes_ReturnsTrue()
        {
            // "RIFF" + размер + "WEBP"
            var webp = new byte[] { 0x52, 0x49, 0x46, 0x46, 0x24, 0x00, 0x00, 0x00, 0x57, 0x45, 0x42, 0x50, 0x56, 0x50 };
            Assert.True(ImageSignatureHelper.IsImage(webp));
        }

        [Fact]
        public void IsImage_RiffWithoutWebp_ReturnsFalse()
        {
            // "RIFF", но с хвостом WAVE (wav-файл) вместо WEBP
            var wav = new byte[] { 0x52, 0x49, 0x46, 0x46, 0x24, 0x00, 0x00, 0x00, 0x57, 0x41, 0x56, 0x45 };
            Assert.False(ImageSignatureHelper.IsImage(wav));
        }

        [Fact]
        public void IsImage_ExeBytes_ReturnsFalse()
        {
            // "MZ" — заголовок exe
            var exe = new byte[] { 0x4D, 0x5A, 0x90, 0x00 };
            Assert.False(ImageSignatureHelper.IsImage(exe));
        }

        [Fact]
        public void IsImage_EmptyOrTooShortData_ReturnsFalse()
        {
            Assert.False(ImageSignatureHelper.IsImage([]));
            Assert.False(ImageSignatureHelper.IsImage([0xFF, 0xD8, 0xFF]));
        }
    }
}

internal class Program
{
    private static void Main(string[] args)
    {
        // Användning
        var compressor = new FileCompressor(new ZipCompression());
        compressor.CompressFile("report.docx");
        compressor.SetStrategy(new RarCompression());
        compressor.CompressFile("report.docx");
    }
    // Strategy interface
    interface ICompression
    {
        void Compress(string file);
    }
    // Concrete strategies
    class ZipCompression : ICompression
    {
        public void Compress(string file) => Console.WriteLine($"Compressing {file} as ZIP");
    }
    class RarCompression : ICompression
    {
        public void Compress(string file) => Console.WriteLine($"Compressing {file} as RAR");
    }
    // Context
    class FileCompressor
    {
        private ICompression _strategy;
        public FileCompressor(ICompression strategy) => _strategy = strategy;
        public void SetStrategy(ICompression strategy) => _strategy = strategy;
        public void CompressFile(string file) => _strategy.Compress(file);
    }
}
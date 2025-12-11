using rgnizePDF.Models;
using System.Collections.Generic;

namespace rgnizePDF.Services
{
    public interface IPdfService
    {
        PdfFileInfo GetPdfInfo(string filePath);
        void SplitPdfAllPages(string inputPath, string outputFolder, string fileNamePrefix);
        void SplitPdfByRanges(string inputPath, string outputFolder, string fileNamePrefix, List<PageRange> ranges);
        void MergePdfs(List<(string filePath, List<int> pageOrder)> files, string outputPath);
        List<PageRange> ParsePageRanges(string rangeString, int maxPage);
    }
}

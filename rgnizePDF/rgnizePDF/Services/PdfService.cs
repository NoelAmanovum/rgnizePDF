using rgnizePDF.Models;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace rgnizePDF.Services
{
    public class PdfService : IPdfService
    {
        public PdfFileInfo GetPdfInfo(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("PDF file not found.", filePath);

            using (var document = PdfReader.Open(filePath, PdfDocumentOpenMode.Import))
            {
                return new PdfFileInfo
                {
                    FilePath = filePath,
                    Name = Path.GetFileName(filePath),
                    PageCount = document.PageCount
                };
            }
        }

        public void SplitPdfAllPages(string inputPath, string outputFolder, string fileNamePrefix)
        {
            if (!File.Exists(inputPath))
                throw new FileNotFoundException("PDF file not found.", inputPath);

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            using (var inputDocument = PdfReader.Open(inputPath, PdfDocumentOpenMode.Import))
            {
                for (int i = 0; i < inputDocument.PageCount; i++)
                {
                    using (var outputDocument = new PdfDocument())
                    {
                        outputDocument.AddPage(inputDocument.Pages[i]);
                        
                        string outputPath = Path.Combine(outputFolder, $"{fileNamePrefix}_{i + 1}.pdf");
                        outputDocument.Save(outputPath);
                    }
                }
            }
        }

        public void SplitPdfByRanges(string inputPath, string outputFolder, string fileNamePrefix, List<PageRange> ranges)
        {
            if (!File.Exists(inputPath))
                throw new FileNotFoundException("PDF file not found.", inputPath);

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            using (var inputDocument = PdfReader.Open(inputPath, PdfDocumentOpenMode.Import))
            {
                int fileNumber = 1;
                foreach (var range in ranges)
                {
                    using (var outputDocument = new PdfDocument())
                    {
                        for (int i = range.Start - 1; i < range.End; i++)
                        {
                            if (i >= 0 && i < inputDocument.PageCount)
                            {
                                outputDocument.AddPage(inputDocument.Pages[i]);
                            }
                        }

                        string outputPath = Path.Combine(outputFolder, $"{fileNamePrefix}_{fileNumber}.pdf");
                        outputDocument.Save(outputPath);
                        fileNumber++;
                    }
                }
            }
        }

        public void MergePdfs(List<(string filePath, List<int> pageOrder)> files, string outputPath)
        {
            if (files == null || files.Count == 0)
                throw new ArgumentException("No files provided for merging.");

            using (var outputDocument = new PdfDocument())
            {
                foreach (var (filePath, pageOrder) in files)
                {
                    if (!File.Exists(filePath))
                        throw new FileNotFoundException($"PDF file not found: {filePath}");

                    using (var inputDocument = PdfReader.Open(filePath, PdfDocumentOpenMode.Import))
                    {
                        if (pageOrder != null && pageOrder.Count > 0)
                        {
                            // Use custom page order
                            foreach (var pageNumber in pageOrder)
                            {
                                if (pageNumber > 0 && pageNumber <= inputDocument.PageCount)
                                {
                                    outputDocument.AddPage(inputDocument.Pages[pageNumber - 1]);
                                }
                            }
                        }
                        else
                        {
                            // Use default order (all pages)
                            for (int i = 0; i < inputDocument.PageCount; i++)
                            {
                                outputDocument.AddPage(inputDocument.Pages[i]);
                            }
                        }
                    }
                }

                outputDocument.Save(outputPath);
            }
        }

        public List<PageRange> ParsePageRanges(string rangeString, int maxPage)
        {
            if (string.IsNullOrWhiteSpace(rangeString))
                throw new ArgumentException("Range string cannot be empty.");

            var ranges = new List<PageRange>();
            var parts = rangeString.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var part in parts)
            {
                var trimmed = part.Trim();
                
                // Check if it's a range (e.g., "1-5")
                if (trimmed.Contains("-"))
                {
                    var rangeParts = trimmed.Split('-');
                    if (rangeParts.Length == 2 && 
                        int.TryParse(rangeParts[0].Trim(), out int start) && 
                        int.TryParse(rangeParts[1].Trim(), out int end))
                    {
                        if (start < 1 || end > maxPage || start > end)
                            throw new ArgumentException($"Invalid range: {trimmed}. Pages must be between 1 and {maxPage}.");

                        ranges.Add(new PageRange { Start = start, End = end });
                    }
                    else
                    {
                        throw new ArgumentException($"Invalid range format: {trimmed}");
                    }
                }
                // Single page number
                else if (int.TryParse(trimmed, out int page))
                {
                    if (page < 1 || page > maxPage)
                        throw new ArgumentException($"Invalid page number: {page}. Must be between 1 and {maxPage}.");

                    ranges.Add(new PageRange { Start = page, End = page });
                }
                else
                {
                    throw new ArgumentException($"Invalid range format: {trimmed}");
                }
            }

            if (ranges.Count == 0)
                throw new ArgumentException("No valid ranges found.");

            return ranges;
        }
    }
}

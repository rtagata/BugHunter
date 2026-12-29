// Fase 2 - Passo 6
using System.Text.RegularExpressions;
using BugHunter.Domain;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using UglyToad.PdfPig;

namespace BugHunter.Infrastructure;

// Extrator de documentos le a base de conhecimento nos cinco formatos:
// markdown, site HTML, PDF, DOCX e XLSX, devolvendo texto com a fonte.
public sealed partial class ExtratorDeDocumentos
{
    // Le todos os documentos da base e devolve um trecho por arquivo.
    public List<TrechoDocumento> LerBase(string pastaBase)
    {
        var trechos = new List<TrechoDocumento>();
        foreach (var caminho in Directory.EnumerateFiles(
                     pastaBase, "*", SearchOption.AllDirectories))
        {
            var texto = Path.GetExtension(caminho).ToLowerInvariant() switch
            {
                ".md" => File.ReadAllText(caminho),
                ".html" => LimparHtml(File.ReadAllText(caminho)),
                ".pdf" => LerPdf(caminho),
                ".docx" => LerDocx(caminho),
                ".xlsx" => LerXlsx(caminho),
                _ => null
            };
            if (string.IsNullOrWhiteSpace(texto)) continue;

            trechos.Add(new TrechoDocumento(
                Path.GetFileName(caminho),
                Path.GetExtension(caminho).TrimStart('.'),
                texto.Trim()));
        }
        return trechos;
    }

    // Remove as tags do HTML e deixa so o texto visivel.
    private static string LimparHtml(string html) =>
        Regex.Replace(html, "<[^>]+>", " ").Replace("  ", " ").Trim();

    // Extrai o texto de todas as paginas do PDF.
    private static string LerPdf(string caminho)
    {
        using var pdf = PdfDocument.Open(caminho);
        return string.Join('\n', pdf.GetPages().Select(p => p.Text));
    }

    // Extrai o texto dos paragrafos do DOCX.
    private static string LerDocx(string caminho)
    {
        using var doc = WordprocessingDocument.Open(caminho, false);
        return string.Join('\n', doc.MainDocumentPart!.Document.Body!
            .Descendants<Paragraph>().Select(p => p.InnerText));
    }

    // Extrai os valores das celulas da primeira planilha do XLSX.
    private static string LerXlsx(string caminho)
    {
        using var planilha = SpreadsheetDocument.Open(caminho, false);
        var parte = planilha.WorkbookPart!.WorksheetParts.First();
        return string.Join(' ', parte.Worksheet
            .Descendants<Cell>().Select(c => c.InnerText));
    }
}
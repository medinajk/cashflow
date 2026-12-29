using PdfSharp.Fonts;
using System.Reflection;
using static System.Net.Mime.MediaTypeNames;

namespace CashFlow.Application.UseCases.Expenses.Report.Pdf.Fonts
{
    public class ExpensesReportFontResolver : IFontResolver
    {
        // Retorna um array de bytes referente ao arquivo da fonte
        public byte[]? GetFont(string faceName)
        {
            var stream = ReadFontFile(faceName);

            if (stream is null)
                stream = ReadFontFile(FontHelper.DEFAULT_FONT);

            var length = (int)stream!.Length;

            // Criar um array de bytes quando já se sabe o tamanho do arquivo melhora a performance
            var data = new byte[length];

            stream.Read(buffer: data, offset: 0, count: length);

            return data;

        }

        public FontResolverInfo? ResolveTypeface(string familyName, bool bold, bool italic)
        {
            return new FontResolverInfo(familyName);
        }

        private Stream? ReadFontFile(string faceName)
        {
            // Um Assembly (.dll) contém todos os metadados do projeto (classes, interfaces, etc.), incluindo os arquivos de fontes que foram adicionados ao projeto.
            var assembly = Assembly.GetExecutingAssembly();

            // Lê como stream o arquivo da fonte
            return assembly.GetManifestResourceStream($"CashFlow.Application.UseCases.Expenses.Report.Pdf.Fonts.{faceName}.ttf");
        }
    }
}

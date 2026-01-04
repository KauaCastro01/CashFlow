using CashFlow_.Model;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Globalization;
using System.Reflection.Metadata;
using iText.Kernel.Colors;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Layout.Borders;
using System.Globalization;
using Document = iText.Layout.Document;
using Color = iText.Kernel.Colors.Color;
using Table = iText.Layout.Element.Table;

namespace CashFlow_.Relatorio
{
    public class RelatorioGeral
    {
        public void GerarRelatorioCashFlow(List<HistoricoModel> dados,string periodoSelecionado)
        {
            string caminho = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
    "Downloads",
    "Relatorio_CashFlow+.pdf"
);

            PdfWriter writer = new PdfWriter(caminho);
            PdfDocument pdf = new PdfDocument(writer);
            Document doc = new Document(pdf);

            // 🎨 Paleta CashFlow+
            Color azulFundo = new DeviceRgb(14, 27, 46);
            Color azulHeader = new DeviceRgb(20, 37, 61);
            Color verdeLucro = new DeviceRgb(62, 209, 167);
            Color vermelhoGasto = new DeviceRgb(231, 76, 60);
            Color branco = ColorConstants.WHITE;
            Color dourado = new DeviceRgb(242, 183, 5);

            // 🏷️ Título
            Paragraph titulo = new Paragraph("CashFlow+ | Relatório Financeiro")
                .SetFontSize(20)
                .SetFontColor(branco)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetBackgroundColor(azulFundo)
                .SetPadding(15);

            doc.Add(titulo);

            // 📆 Subtítulo
            doc.Add(new Paragraph($"Período: {periodoSelecionado}")
                .SetFontSize(11)
                .SetFontColor(branco)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetBackgroundColor(azulHeader)
                .SetPaddingBottom(10));

            doc.Add(new Paragraph("\n"));

            // 📊 Tabela
            Table table = new Table(5).UseAllAvailableWidth();

            string[] headers = { "Título", "Categoria", "Tipo", "Valor", "Data" };

            foreach (var h in headers)
            {
                table.AddHeaderCell(
                    new Cell()
                    .Add(new Paragraph(h))
                    .SetBackgroundColor(azulHeader)
                    .SetFontColor(branco)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetPadding(8)
                );
            }

            decimal total = 0;

            foreach (var item in dados)
            {
                Color corTipo = item.Tipo == "Lucro" ? verdeLucro : vermelhoGasto;

                table.AddCell(Celula(item.Titulo));
                table.AddCell(Celula(item.Categoria));
                table.AddCell(
                    new Cell()
                        .Add(new Paragraph(item.Tipo))
                        .SetFontColor(corTipo)
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetPadding(6)
                );

                table.AddCell(
                    new Cell()
                        .Add(new Paragraph(item.Valor.ToString("C", new CultureInfo("pt-BR"))))
                        .SetFontColor(corTipo)
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetPadding(6)
                );

                table.AddCell(Celula(item.Data.ToString("dd/MM/yyyy")));

                total += item.Tipo == "Lucro" ? item.Valor : -item.Valor;
            }

            doc.Add(table);

            // 💰 Total Geral
            doc.Add(new Paragraph("\n"));

            doc.Add(new Paragraph($"Saldo Final: {total.ToString("C", new CultureInfo("pt-BR"))}")
                .SetFontSize(14)
                .SetFontColor(total >= 0 ? verdeLucro : vermelhoGasto)
                .SetTextAlignment(TextAlignment.RIGHT));

            // 📌 Rodapé
            doc.Add(new Paragraph("\nGerado por CashFlow+ | RWB Software")
                .SetFontSize(9)
                .SetFontColor(dourado)
                .SetTextAlignment(TextAlignment.CENTER));

            doc.Close();

            MessageBox.Show("Relatório gerado com sucesso!", "CashFlow+",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 🔧 Helper
        private Cell Celula(string texto)
        {
            return new Cell()
                .Add(new Paragraph(texto))
                .SetTextAlignment(TextAlignment.CENTER)
                .SetPadding(6)
                .SetBorderBottom(new SolidBorder(new DeviceRgb(20, 37, 61), 0.5f));
        }
    }
}

using iTextSharp.text;
using iTextSharp.text.pdf;
using SmartBook.Domain.Entities;
using System.Threading.Tasks;
using System.IO;


namespace SmartBook.Application.Services
{
    public class PdfService
    {
        public async Task<byte[]> GenerarComprobanteVentaAsync(Venta venta, Cliente cliente)
        {
            return await Task.Run(() =>
            {
                using var memoryStream = new MemoryStream();
                var document = new Document(PageSize.LETTER, 50, 50, 25, 25);
                var writer = PdfWriter.GetInstance(document, memoryStream);

                document.Open();

                // Colores personalizados
                var colorGrisOscuro = new BaseColor(64, 64, 64);
                var colorGris = new BaseColor(128, 128, 128);

                // Fuentes
                var fontTitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.BLACK);
                var fontSubtitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14, colorGrisOscuro);
                var fontNormal = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.BLACK);
                var fontBold = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.BLACK);
                var fontSmall = FontFactory.GetFont(FontFactory.HELVETICA, 8, colorGris);


                // Encabezado
                var titulo = new Paragraph("CORPORACIÓN UNIVERSITARIA DEL CARIBE - CECAR", fontTitulo);
                titulo.Alignment = Element.ALIGN_CENTER;
                document.Add(titulo);

                var subtitulo = new Paragraph("Centro de Idiomas - SmartBook", fontSubtitulo);
                subtitulo.Alignment = Element.ALIGN_CENTER;
                subtitulo.SpacingAfter = 10;
                document.Add(subtitulo);

                var linea = new Paragraph("_____________________________________________________________________________________________________________");
                linea.Alignment = Element.ALIGN_CENTER;
                linea.SpacingAfter = 15;
                document.Add(linea);

                // Título del comprobante
                var tituloComprobante = new Paragraph("COMPROBANTE DE VENTA", fontSubtitulo);
                tituloComprobante.Alignment = Element.ALIGN_CENTER;
                tituloComprobante.SpacingAfter = 15;
                document.Add(tituloComprobante);

                // Información de la venta
                var tablaDatos = new PdfPTable(2);
                tablaDatos.WidthPercentage = 100;
                tablaDatos.SpacingBefore = 10;
                tablaDatos.SpacingAfter = 15;

                AgregarCeldaDato(tablaDatos, "Número de Recibo:", fontBold);
                AgregarCeldaDato(tablaDatos, venta.NumeroReciboPago, fontNormal);

                AgregarCeldaDato(tablaDatos, "Fecha:", fontBold);
                AgregarCeldaDato(tablaDatos, venta.Fecha.ToString("dd/MM/yyyy HH:mm"), fontNormal);

                AgregarCeldaDato(tablaDatos, "Cliente:", fontBold);
                AgregarCeldaDato(tablaDatos, cliente.Nombres, fontNormal);

                AgregarCeldaDato(tablaDatos, "Identificación:", fontBold);
                AgregarCeldaDato(tablaDatos, cliente.Identificacion, fontNormal);

                document.Add(tablaDatos);

                // Detalles de los libros
                var tituloDetalles = new Paragraph("DETALLE DE LA COMPRA", fontSubtitulo);
                tituloDetalles.SpacingBefore = 10;
                tituloDetalles.SpacingAfter = 10;
                document.Add(tituloDetalles);

                var tablaDetalles = new PdfPTable(5);
                tablaDetalles.WidthPercentage = 100;
                tablaDetalles.SetWidths(new float[] { 30f, 15f, 10f, 15f, 15f });

                // Encabezados
                AgregarCeldaEncabezado(tablaDetalles, "Libro", fontBold);
                AgregarCeldaEncabezado(tablaDetalles, "Lote", fontBold);
                AgregarCeldaEncabezado(tablaDetalles, "Cant.", fontBold);
                AgregarCeldaEncabezado(tablaDetalles, "Precio Unit.", fontBold);
                AgregarCeldaEncabezado(tablaDetalles, "Subtotal", fontBold);

                // Detalles
                foreach (var detalle in venta.Detalles)
                {
                    AgregarCeldaDetalle(tablaDetalles, $"{detalle.LibroId}", fontNormal); // Aquí deberías tener el nombre del libro
                    AgregarCeldaDetalle(tablaDetalles, detalle.Lote, fontNormal);
                    AgregarCeldaDetalle(tablaDetalles, detalle.Unidades.ToString(), fontNormal);
                    AgregarCeldaDetalle(tablaDetalles, $"${detalle.ValorUnitario:N0}", fontNormal);
                    AgregarCeldaDetalle(tablaDetalles, $"${detalle.Subtotal:N0}", fontNormal);
                }

                document.Add(tablaDetalles);

                // Total
                var tablaTotal = new PdfPTable(2);
                tablaTotal.WidthPercentage = 40;
                tablaTotal.HorizontalAlignment = Element.ALIGN_RIGHT;
                tablaTotal.SpacingBefore = 15;

                var celdaTotalLabel = new PdfPCell(new Phrase("TOTAL:", fontBold));
                celdaTotalLabel.Border = Rectangle.NO_BORDER;
                celdaTotalLabel.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdaTotalLabel.PaddingRight = 10;
                tablaTotal.AddCell(celdaTotalLabel);

                var celdaTotalValor = new PdfPCell(new Phrase($"${venta.Total:N0}", fontTitulo));
                celdaTotalValor.Border = Rectangle.NO_BORDER;
                celdaTotalValor.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdaTotalValor.BackgroundColor = new BaseColor(240, 240, 240);
                tablaTotal.AddCell(celdaTotalValor);

                document.Add(tablaTotal);

                // Observaciones
                if (!string.IsNullOrEmpty(venta.Observaciones))
                {
                    var observaciones = new Paragraph($"\nObservaciones: {venta.Observaciones}", fontNormal);
                    observaciones.SpacingBefore = 15;
                    document.Add(observaciones);
                }

                // Pie de página
                var piePagina = new Paragraph("\n\nGracias por su compra", fontSmall);
                piePagina.Alignment = Element.ALIGN_CENTER;
                piePagina.SpacingBefore = 30;
                document.Add(piePagina);

                var contacto = new Paragraph("Centro de Idiomas CECAR - Sincelejo, Sucre\nTeléfono: (5) 280 4088", fontSmall);
                contacto.Alignment = Element.ALIGN_CENTER;
                document.Add(contacto);

                document.Close();
                writer.Close();

                return memoryStream.ToArray();
            });
        }

        private void AgregarCeldaDato(PdfPTable tabla, string texto, Font fuente)
        {
            var celda = new PdfPCell(new Phrase(texto, fuente));
            celda.Border = Rectangle.NO_BORDER;
            celda.PaddingBottom = 5;
            tabla.AddCell(celda);
        }

        private void AgregarCeldaEncabezado(PdfPTable tabla, string texto, Font fuente)
        {
            var celda = new PdfPCell(new Phrase(texto, fuente));
            celda.BackgroundColor = new BaseColor(51, 51, 102);
            celda.HorizontalAlignment = Element.ALIGN_CENTER;
            celda.Padding = 5;
            celda.BorderColor = BaseColor.WHITE;
            var phrase = new Phrase(texto, fuente);
            phrase.Font.Color = BaseColor.WHITE;
            celda.Phrase = phrase;
            tabla.AddCell(celda);
        }

        private void AgregarCeldaDetalle(PdfPTable tabla, string texto, Font fuente)
        {
            var celda = new PdfPCell(new Phrase(texto, fuente));
            celda.HorizontalAlignment = Element.ALIGN_CENTER;
            celda.Padding = 5;
            celda.BorderColor = new BaseColor(200, 200, 200);
            tabla.AddCell(celda);
        }
    }
}

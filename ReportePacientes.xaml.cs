using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Geom;
using System.IO;

namespace Interfaces
{
    /// <summary>
    /// Lógica de interacción para Window2.xaml
    /// </summary>
    public partial class ReportePacientes : Window
    {
        public ReportePacientes()
        {
            InitializeComponent();

            // Aquí le decimos a la tabla que use la lista que llenamos en la otra ventana
            dgReporte.ItemsSource = MainWindow.ListaMascotasGlobal;

            // Actualizamos el contador de pacientes
            txtTotalPacientes.Text = MainWindow.ListaMascotasGlobal.Count.ToString();
        }

        private void btnExportarPDF_Click(object sender, RoutedEventArgs e)
        {
            string nombreArchivo = "Reporte_Veterinaria.pdf";

            try
            {
                using (iText.Kernel.Pdf.PdfWriter writer = new iText.Kernel.Pdf.PdfWriter(nombreArchivo))
                {
                    using (iText.Kernel.Pdf.PdfDocument pdf = new iText.Kernel.Pdf.PdfDocument(writer))
                    {
                        iText.Layout.Document documento = new iText.Layout.Document(pdf, iText.Kernel.Geom.PageSize.A4);

                        // 1. Título
                        iText.Layout.Element.Paragraph titulo = new iText.Layout.Element.Paragraph("INFORME DIARIO DE PACIENTES")
                            .SetFontSize(20)
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                            .SetMarginBottom(20);

                        documento.Add(titulo);

                        // 2. Tabla
                        iText.Layout.Element.Table tabla = new iText.Layout.Element.Table(4).UseAllAvailableWidth();

                        // Cabeceras (Agregamos el texto directamente)
                        tabla.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("Código")));
                        tabla.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("Nombre")));
                        tabla.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("Edad")));
                        tabla.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("Raza")));

                        // 3. Llenar con los datos de tu lista
                        foreach (var mascota in MainWindow.ListaMascotasGlobal)
                        {
                            tabla.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(mascota.Codigo ?? "")));
                            tabla.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(mascota.Nombre ?? "")));
                            tabla.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(mascota.Edad ?? "")));
                            tabla.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(mascota.Raza ?? "")));
                        }

                        documento.Add(tabla);
                        documento.Close();
                    }
                }

                MessageBox.Show("¡PDF creado con éxito!");

                // Intenta abrir el PDF
                if (System.IO.File.Exists(nombreArchivo))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(nombreArchivo) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar: " + ex.Message);
            }
        }



    }

}

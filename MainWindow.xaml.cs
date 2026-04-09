using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace Interfaces // <--- Verifica que este nombre coincida con tu proyecto
{
    public partial class MainWindow : Window
    {
        // Esta es la lista global donde se guardarán las mascotas temporalmente
        public static ObservableCollection<Mascota> ListaMascotasGlobal = new ObservableCollection<Mascota>();

        public MainWindow()
        {
            InitializeComponent();
        }

        // Este es el método que se activa al hacer clic en GUARDAR
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Creamos el objeto mascota con lo que escribiste en los cuadros
                Mascota nuevaMascota = new Mascota()
                {
                    Codigo = txtCodigo.Text,
                    Nombre = txtNombre.Text,
                    Edad = txtEdad.Text,
                    Raza = txtRaza.Text
                };

                // Agregamos la mascota a la lista
                ListaMascotasGlobal.Add(nuevaMascota);

                // Mostramos un mensaje de éxito
                MessageBox.Show("¡Mascota " + nuevaMascota.Nombre + " guardada con éxito!");

                // Limpiamos los cuadros para el siguiente registro
                txtCodigo.Clear();
                txtNombre.Clear();
                txtEdad.Clear();
                txtRaza.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hubo un error al guardar: " + ex.Message);
            }
        }

        private void btnVolver_Click(object sender, RoutedEventArgs e)
        {
            // Aquí va la lógica para regresar al menú
            Principal menu = new Principal();
            menu.Show();
            this.Close();
        }

        private void txtEdad_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }
    }

    // Esta es la clase "molde" para tus mascotas
    public class Mascota
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Edad { get; set; }
        public string Raza { get; set; }
    }
}
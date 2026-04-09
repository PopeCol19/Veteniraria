using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Interfaces
{
    /// <summary>
    /// Lógica de interacción para Principal.xaml
    /// </summary>
    public partial class Principal : Window
    {
        public Principal()
        {
            InitializeComponent();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
         MainWindow P= new MainWindow();
            P.Show();
            this.Close();
        }
        
        private void MenuItem_Click_1(object sender, RoutedEventArgs e) 
        {
            Window1 P = new Window1();
            P.Show();
            this.Close();
        }

        private void MenuItem_Click2(object sender, RoutedEventArgs e)
        {
            ReportePacientes P = new ReportePacientes();
            P.Show();
            this.Close();
        }


    }
    }

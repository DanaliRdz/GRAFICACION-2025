using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Path = System.IO.Path;

namespace PrimitivasDeGraficacion
{
    public class AbrirGuardarImagenViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public ICommand AbrirCommand { get; set; }
        public ICommand GuardarCommand { get; set; }
        public BitmapSource Imagen { get; set; }

        void Abrir()
        {
            OpenFileDialog dlg = new() { Filter = "Imagenes|*.png;*.jpg;*.bmp" };
            if (dlg.ShowDialog() == true)
            {
                Imagen = new BitmapImage(new Uri(dlg.FileName));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Imagen)));
            }
        }

        void Guardar()
        {
            SaveFileDialog dlg = new() { Filter = "PNG|*.png|JPG|*.jpg" };
            if (dlg.ShowDialog() == true)
            {
                String path = dlg.FileName;
                BitmapEncoder encoder;
                if (Path.GetExtension(path).ToLower() == ".jpg")
                {
                    encoder = new JpegBitmapEncoder();
                }
                else
                {
                    encoder = new PngBitmapEncoder();
                }
                encoder.Frames.Add(BitmapFrame.Create(Imagen));

                var fs = new FileStream(path, FileMode.Create);
                encoder.Save(fs);
                fs.Close();
            }
        }

        public AbrirGuardarImagenViewModel()
        {
            AbrirCommand = new RelayCommand(Abrir);
            GuardarCommand = new RelayCommand(Guardar);
        }
    }
}

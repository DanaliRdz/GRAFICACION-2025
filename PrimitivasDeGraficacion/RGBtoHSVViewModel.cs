using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace PrimitivasDeGraficacion
{
    public class RGBtoHSVViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private byte r;
        private byte g;
        private byte b;

        public byte R
        {
            get { return r; }
            set
            {
                r = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(R)));
                ObtenerColor();
            }

        }
        public byte G
        {
            get { return g; }
            set
            {
                g = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(G)));
                ObtenerColor();
            }

        }
        public byte B
        {
            get { return b; }
            set
            {
                b = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(B)));
                ObtenerColor();
            }

        }

        public Brush? ColorRectangulo { get; set; }
        public string ColorHSV { get; set; } = "";
        public void RGBaHSV()
        {

            //Normalizar
            double rn, gn, bn;
            rn = R / 255.0;
            gn = G / 255.0;
            bn = B / 255.0;
            //Valores auxiliares
            double max = Math.Max(rn, Math.Max(gn, bn));
            double min = Math.Min(rn, Math.Min(gn, bn));
            double d = max - min;
            //Encontrar HSV
            double H = 0, S, V;
            V = max;
            S = (max == 0) ? 0 : d / max;

            if (d == 0)
                H = 0;
            else if (max == rn)
                H = 60 * ((gn - bn) / d % 6);
            else if (max == gn)
                H = 60 * ((bn - rn) / d + 2);
            else if (max == bn)
                H = 60 * ((rn - gn) / d + 4);
            if (H < 0)
                H += 360;
            S *= 100;
            V *= 100;
            ColorHSV = $"HSV: {H}°, {S}%, {V}%";
        }
        public void ObtenerColor()
        {
            ColorRectangulo = new SolidColorBrush(Color.FromRgb(R, G, B));
            RGBaHSV();
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
        }
        public RGBtoHSVViewModel()
        {
            R = 0;
            G = 0;
            B = 0;
            ObtenerColor();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StazioneMeteoGiacomoZanni
{
    abstract class CStazioneMeteo
    {
        private int _numerostazione;
        private double _pressione;
        private double[] _temperatura;
        private double _pioggia;
        private double _umidità;
        private double _velocitàvento;

        public int NumeroStazione
        {
            get { return _numerostazione; }
            set { _numerostazione = value; }
        }

        public double Pressione
        {
            get { return _pressione; }
            set { _pressione = value; }
        }

        public double[] Temperatura
        {
            get { return _temperatura; }
            set { _temperatura = value; }
        }

        public double Pioggia
        {
            get { return _pioggia; }
            set { _pioggia = value; }
        }

        public double Umidità
        {
            get { return _umidità; }
            set { _umidità = value; }
        }

        public double VelocitàVento
        {
            get { return _velocitàvento; }
            set { _velocitàvento = value; }
        }

        public CStazioneMeteo(int numerostazione, double pressione, double[] temperatura, double pioggia, double umidità, double velocitàvento)
        {
            NumeroStazione = numerostazione;
            Pressione = pressione;
            Temperatura = temperatura;
            Pioggia = pioggia;
            Umidità = umidità;
            VelocitàVento = velocitàvento;
        }

        abstract void StationNumber()
        {
            Console.WriteLine($"Il numero di questa stazione è {NumeroStazione}");
        }

        abstract void Pressure()
        {
            Console.WriteLine($"La pressione è di {Pressione}hPa");
        }

        abstract void Temperature()
        {
            Console.WriteLine($"Le temperature rilevate oggi sono {Temperatura}");
        }

        abstract void Rain()
        {
            Console.WriteLine($"Le precipitazioni di oggi ammontano a {Pioggia}mm");
        }

        abstract void Humidity()
        {
            Console.WriteLine($"L'umidita rilevata è del {Umidità}%");
        }

        abstract void WindSpeed()
        {
            Console.WriteLine($"Il vento è arrivato a soffiare {VelocitàVento}km/h");
        }


    }
}

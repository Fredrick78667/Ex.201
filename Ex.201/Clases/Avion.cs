using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex._201.Clases
{
    public class Avion
    {

        private static int contador = 1;

        private int id;
        private string modelo;
        private string marca;
        private int capacidad;
        private string tipoMotor;
        private DateTime fechaCreacion;
        private string codigoInterno;

        public int Id => id;
        public string Modelo { get => modelo; set => modelo = value; }
        public string Marca { get => marca; set => marca = value; }
        public int Capacidad { get => capacidad; set => capacidad = value; }
        public string TipoMotor { get => tipoMotor; set => tipoMotor = value; }
        public DateTime FechaCreacion => fechaCreacion;
        public string CodigoInterno => codigoInterno;

        public Avion(string modelo, string marca, int capacidad, string tipoMotor)
        {
            this.id = contador++;
            this.modelo = modelo;
            this.marca = marca;
            this.capacidad = capacidad;
            this.tipoMotor = tipoMotor;
            this.fechaCreacion = DateTime.Now;
            this.codigoInterno = $"AV-{id}-{DateTime.Now.Year}";
        }

        public override string ToString()
        {
            return $"{id}|{modelo}|{marca}|{capacidad}|{tipoMotor}|{fechaCreacion}|{codigoInterno}";
        }

        public static Avion FromString(string data)
        {
            var parts = data.Split('|');
            return new Avion(parts[1], parts[2], int.Parse(parts[3]), parts[4])
            {
                fechaCreacion = DateTime.Parse(parts[5]),
                codigoInterno = parts[6],
                id = int.Parse(parts[0])
            };
        }
    }
}


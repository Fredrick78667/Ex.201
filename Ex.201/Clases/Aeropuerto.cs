using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex._201.Clases
{
    public class Aeropuerto
    {

        private static int contador = 1;

        private int id;
        private string ciudad;
        private string pais;
        private string nombre;
        private int numeroPistas;
        private DateTime fechaRegistro;
        private string codigoIATA;

        public int Id => id;
        public string Ciudad { get => ciudad; set => ciudad = value; }
        public string Pais { get => pais; set => pais = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public int NumeroPistas { get => numeroPistas; set => numeroPistas = value; }
        public DateTime FechaRegistro => fechaRegistro;
        public string CodigoIATA => codigoIATA;

        public Aeropuerto(string ciudad, string pais, string nombre, int numeroPistas)
        {
            this.id = contador++;
            this.ciudad = ciudad;
            this.pais = pais;
            this.nombre = nombre;
            this.numeroPistas = numeroPistas;
            this.fechaRegistro = DateTime.Now;
            this.codigoIATA = $"AP-{id}-{ciudad.Substring(0, 2).ToUpper()}";
        }

        public override string ToString()
        {
            return $"{id}|{ciudad}|{pais}|{nombre}|{numeroPistas}|{fechaRegistro}|{codigoIATA}";
        }

        public static Aeropuerto FromString(string data)
        {
            var parts = data.Split('|');
            return new Aeropuerto(parts[1], parts[2], parts[3], int.Parse(parts[4]))
            {
                fechaRegistro = DateTime.Parse(parts[5]),
                codigoIATA = parts[6],
                id = int.Parse(parts[0])
            };
        }
    }
}


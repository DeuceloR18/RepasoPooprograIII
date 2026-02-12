using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_personajes_videojuegos
{
    internal abstract class Personaje
    {
        protected string nombre;
        protected int vida;
        protected int ataque;
        protected int tipo; 

        public Personaje(string nombre, int vida, int ataque, int tipo)
        {
            this.nombre = nombre;
            this.vida = vida;
            this.ataque = ataque;
            this.tipo = tipo;

        }

        public virtual void atacar()
        {
            Console.WriteLine($"{nombre} ataca con {ataque} puntos de daño.");
        }

        public abstract void Defender();


        public void mostrarInformacion()
        {
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("Informacion del Personaje");
            Console.WriteLine($"nombre: {nombre}");
            Console.WriteLine($"vida: {vida}");
            Console.WriteLine($"ataque: {ataque}");
            Console.WriteLine($"tipo: {(tipo == 1 ? "Aliado" : "Villano")}");
        }
       

    }
}

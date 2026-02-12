using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Sistema_de_personajes_videojuegos
{
    internal class Mago: Personaje
    {
        public Mago(string nombre, int tipo)
            : base(nombre, 80, 45, tipo)
        {
            
            
        }
        public override void atacar()
        {
            Console.WriteLine($"El mago {nombre} lanza un hechizo causando un {ataque} de daño");
        }
        internal void recibirdanio(int danio)
        {
            vida -= danio;
            if (vida < 0) vida = 0;
           
            Console.WriteLine($"{nombre} recibe daño mágico. Vida restante: {vida}");
        }

        public override void Defender()
        {
            Console.WriteLine($"{nombre} se envuelve en una barrera mágica brillante");
        }
        
    }
}

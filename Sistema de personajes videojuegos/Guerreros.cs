using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Sistema_de_personajes_videojuegos
{
    internal class Guerrero : Personaje
    {
        private int defensa;
        private int fuerza;

        public Guerrero(string nombre, int tipo)
            : base(nombre,120, 130, tipo)
        {
            this.defensa = 35;
            this.fuerza = 35;
        }
        public override void atacar()
        {
            Console.WriteLine($"El guerrero {nombre} golpea fuerte con su espada causando un {ataque} de daño");
        }

        public override void Defender()
        {
            Console.WriteLine($"{nombre} levanta su pesado escudo para bloquear el próximo golpe");
            this.defensa += 10; 
             Console.WriteLine($"{nombre} aumenta su defensa a {defensa} por este turno.");
        }





    }
}

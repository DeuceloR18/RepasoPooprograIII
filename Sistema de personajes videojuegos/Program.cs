using Sistema_de_personajes_videojuegos;
using System.Security.Cryptography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
class program
{
    static void Main(string[] args)
    {
        Personaje p1 = new Guerrero("Arthas", 1);
        Personaje p2 = new Mago("Morgana", 2);

        p1.mostrarInformacion();
        p1.atacar();
        p1.Defender();

        Console.WriteLine();

        p2.mostrarInformacion();
        p2.atacar();

        p2.Defender();



        Console.ReadLine();



    }
    }

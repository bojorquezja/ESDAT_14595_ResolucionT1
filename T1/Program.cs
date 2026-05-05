using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using T1;

internal static class Program
{
    static void Main()
    {
        ListaEnlazadaS listaCar = new ListaEnlazadaS();

        listaCar.AgregaDosCarros("Toyota", 4, 1600, "Ford", 2, 2000);
        listaCar.AgregaDosCarros("Honda", 4, 1800, "Chevrolet", 5, 2500);
        Console.WriteLine(listaCar.ToString());
        //listaCar.AgregaDosCarros("Nissan", 2, 1400, "BMW", 4, 3000);
        //listaCar.AgregaDosCarros("Kia", 4, 1300, "Mazda", 2, 2000);
        /*
        listaCar.QuitaPenultimoCarro(); 
        
        Console.WriteLine("Contenido de listaCar (7 elementos):");
        

        Console.WriteLine("Lista con carros entre 2 y 4 puertas:");
        ListaEnlazadaS segunPuerta = listaCar.ListaSegunPuerta(2, 4);
        Console.WriteLine(segunPuerta.ToString());

        Console.WriteLine("Quitar penúltimo de listaCar:");
        listaCar.QuitaPenultimoCarro();
        Console.WriteLine(listaCar.ToString());
        */
        ListaEnlazadaS segunda = new ListaEnlazadaS();
        segunda.AgregaDosCarros("Audi", 4, 2000, "Hyundai", 4, 1600);
        segunda.AgregaDosCarros("Volkswagen", 2, 1400, "Seat", 4, 1800);
        segunda.AgregaDosCarros("Renault", 5, 1600, "Tesla", 4, 0);
        //segunda.AgregaDosCarros("BMW", 5, 2000, "Tesla", 3, 0);
        Console.WriteLine(segunda.ToString());
        //Console.WriteLine("Segunda lista:");
        

        ListaEnlazadaS mezclada = listaCar.MezclaParImpar(segunda);
        Console.WriteLine("Mezcla (impares de listaCar + pares de segunda, intercalados):");
        Console.WriteLine(mezclada.ToString());
    }
}
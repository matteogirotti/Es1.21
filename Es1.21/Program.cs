using System;
using System.Collections.Generic;
using System.Threading;

class Program
{
    static Queue<int> coda = new Queue<int>();
    static object lucchetto = new object();
    static void Produttore()
    {
        Random random = new Random();
        while (true)
        {
            int numero = random.Next(0, 11);
            lock (lucchetto)
            {
                coda.Enqueue(numero);
                Console.WriteLine("Prodotto: " + numero);
                Monitor.Pulse(lucchetto);
            }
            if (numero == 0)
            {
                Console.WriteLine("Produttore terminato");
                return;
            }
            Thread.Sleep(100);
        }
    }
    static void Consumatore()
    {
        while (true)
        {
            int numero;
            lock (lucchetto)
            {
                while (coda.Count == 0)
                {
                    Monitor.Wait(lucchetto);
                }
                numero = coda.Dequeue();
            }
            Console.WriteLine("Consumato: " + numero);
            if (numero == 0)
            {
                Console.WriteLine("Consumatore terminato");
                return;
            }
            Thread.Sleep(1000);
        }
    }
    static void Main(string[] args)
    {
        Thread produttore = new Thread(Produttore);
        Thread consumatore = new Thread(Consumatore);
        produttore.Start();
        consumatore.Start();
        produttore.Join();
        consumatore.Join();
        Console.WriteLine("Fine programma");
    }
}
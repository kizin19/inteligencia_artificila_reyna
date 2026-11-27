using System;
using System.Collections.Generic;
class Program
{
    static List<string> hechos = new List<string>();
    static int tiempo;

    static bool Tiene(string h)
    {
        return hechos.Contains(h);
    }


    static bool Agregar(string h)
    {
        if (Tiene(h)) return false;
        hechos.Add(h);
        Console.WriteLine("   Hecho nuevo: " + h);
        return true;
    }


    static bool R1()
    {
        if (Tiene("plazo30") && Tiene("etiquetaIntacta"))
            return Agregar("devolucionElegible");
        return false;
    }

    static bool R2()
    {
        if (Tiene("devolucionElegible") || Tiene("productoElectronico") && Tiene("clienteRecurrente"))
            return Agregar("rembolsoInstantaneo");
        return false;
    }

    static bool R3()
    {
        if (Tiene("rembolsoInstantaneo"))
            return Agregar("guiaRetorno");
        return false;
    }

    static bool R4()
    {
        if (Tiene("devolucionElegible") && Tiene("productoElectronico"))
            return Agregar("revisionTecnica");
        return false;
    }

    static void Motor()
    {
        int ciclo = 0;
        while (true)
        {
            ciclo++;
            Console.WriteLine("Ciclo " + ciclo);


            if (R1()) Console.WriteLine("   (se disparo R1)");
            else if (R2()) Console.WriteLine("   (se disparo R2)");
            else if (R3()) Console.WriteLine("   (se disparo R3)");
            else if (R4()) Console.WriteLine("   (se disparo R4)");
            else
            {
                Console.WriteLine("   Ninguna regla se puede disparar. Fin.");
                break;
            }
        }

        Console.WriteLine("\nRESULTADO:");
        bool hayAlgo = false;
        int prioridad = 0;
        foreach (string h in hechos)
        {
            if (h.StartsWith("guiaRetorno"))
            {
                Console.WriteLine("nivel 90 " + h);
                prioridad = 90;
                hayAlgo = true;

            }
            else if (h.StartsWith("rembolsoInstantaneo"))
            {
                Console.WriteLine("nivel 80  " + h);
                prioridad = 80;
                hayAlgo = true;
            }
            else if (h.StartsWith("revisionTecnica")) 
            {
                
                Console.WriteLine("nivel 75  " + h);
                prioridad = 75;
                hayAlgo = true;
            }
            else if (h.StartsWith("devolucion"))
            {
                Console.WriteLine("nivel 60  " + h);
                prioridad = 60;
                hayAlgo = true;
            }
        }
        
        if (!hayAlgo) Console.WriteLine("no hay devolucion.");
    }

    static void Caso(  params string[] iniciales)
    {
        hechos.Clear();
        hechos.AddRange(iniciales);

        Console.WriteLine("Hechos: " + string.Join(", ", iniciales) );
        Motor();
    }

    static void Main()
    {
        Caso("CASO 1:","plazo30","etiquetaIntacta","clienteRecurrente" );

        Caso("CASO 2:", 
            "plazo30","etiquetaIntacta","productoElectronico");

        Caso("CASO 3:", "plazo30","clienteRecurrente" );

        Console.WriteLine("\nPresiona una tecla para salir");
        Console.ReadKey();
    }
}


    

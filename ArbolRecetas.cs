using System;
using System.Collections.Generic;

public class ArbolRecetas
{
    public Nodo Raiz { get; set; }

    public ArbolRecetas()
    {
        ConstruirArbol();
    }

    private void ConstruirArbol()
    {
        Raiz = new Nodo("Repostería");

        // Categorias de Repostería
        Nodo cupcakes = new Nodo("Cupcakes");
        Nodo galletas = new Nodo("Galletas");
        Nodo pasteles = new Nodo("Pasteles");
        Nodo muffins = new Nodo("Muffins");

        Raiz.AgregarHijo(cupcakes);
        Raiz.AgregarHijo(galletas);
        Raiz.AgregarHijo(pasteles);
        Raiz.AgregarHijo(muffins);

        // SUBRECETAS CUPCAKES
        Nodo cupcakeVainilla = new Nodo("Cupcake de Vainilla");
        cupcakeVainilla.Atributos.Add("Tiempo", "25 minutos");
        cupcakeVainilla.Atributos.Add("Ingredientes", "Harina, azúcar, mantequilla, vainilla, huevos");
        cupcakeVainilla.Atributos.Add("Dificultad", "Fácil");

        Nodo cupcakeChocolate = new Nodo("Cupcake de Chocolate");
        cupcakeChocolate.Atributos.Add("Tiempo", "30 minutos");
        cupcakeChocolate.Atributos.Add("Ingredientes", "Cacao, harina, azúcar, mantequilla");
        cupcakeChocolate.Atributos.Add("Dificultad", "Media");

        cupcakes.AgregarHijo(cupcakeVainilla);
        cupcakes.AgregarHijo(cupcakeChocolate);

        // SUBRECETAS GALLETAS
        Nodo galletaChispas = new Nodo("Galletas con Chispas de Chocolate");
        galletaChispas.Atributos.Add("Tiempo", "20 minutos");
        galletaChispas.Atributos.Add("Ingredientes", "Harina, azúcar, mantequilla, chispas de chocolate");
        galletaChispas.Atributos.Add("Dificultad", "Fácil");

        Nodo galletaAvena = new Nodo("Galletas de Avena");
        galletaAvena.Atributos.Add("Tiempo", "15 minutos");
        galletaAvena.Atributos.Add("Ingredientes", "Avena, azúcar morena, mantequilla");
        galletaAvena.Atributos.Add("Dificultad", "Fácil");

        galletas.AgregarHijo(galletaChispas);
        galletas.AgregarHijo(galletaAvena);

        // SUBRECETAS PASTELES
        Nodo pastelTresLeches = new Nodo("Pastel Tres Leches");
        pastelTresLeches.Atributos.Add("Tiempo", "1 hora");
        pastelTresLeches.Atributos.Add("Ingredientes", "Leche, harina, azúcar, huevos");
        pastelTresLeches.Atributos.Add("Dificultad", "Media");

        pastelTresLeches.Atributos.Add("Porciones", "12");

        pasteles.AgregarHijo(pastelTresLeches);

        // SUBRECETAS MUFFINS
        Nodo muffinArandano = new Nodo("Muffin de Arándano");
        muffinArandano.Atributos.Add("Tiempo", "25 minutos");
        muffinArandano.Atributos.Add("Ingredientes", "Harina, azúcar, arándanos");
        muffinArandano.Atributos.Add("Dificultad", "Fácil");

        muffins.AgregarHijo(muffinArandano);
    }

    // --- Recorrido ---
    public void Recorrer(Nodo nodo, int nivel = 0)
    {
        Console.WriteLine(new string('-', nivel * 2) + nodo.Nombre);

        foreach (var hijo in nodo.Hijos)
            Recorrer(hijo, nivel + 1);
    }

    // --- Navegación ---
    public void Navegar()
    {
        Nodo actual = Raiz;

        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Estás en: {actual.Nombre}");
            Console.WriteLine("Hijos:");

            for (int i = 0; i < actual.Hijos.Count; i++)
                Console.WriteLine($"{i + 1}. {actual.Hijos[i].Nombre}");

            Console.WriteLine("0. Regresar");
            Console.Write("Selecciona una opción: ");
            string input = Console.ReadLine();

            if (input == "0") return;

            int opcion;
            if (int.TryParse(input, out opcion) && opcion >= 1 && opcion <= actual.Hijos.Count)
            {
                actual = actual.Hijos[opcion - 1];

                if (actual.EsHoja())
                {
                    MostrarAtributos(actual);
                    Console.WriteLine("Presiona ENTER para continuar...");
                    Console.ReadLine();
                    return;
                }
            }
        }
    }

    public void MostrarAtributos(Nodo hoja)
    {
        Console.WriteLine($"\nInformación de {hoja.Nombre}");
        Console.WriteLine("------------------------------");

        foreach (var item in hoja.Atributos)
            Console.WriteLine($"{item.Key}: {item.Value}");

        Console.WriteLine();
    }
}

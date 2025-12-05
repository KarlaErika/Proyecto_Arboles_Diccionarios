using System;
using System.Collections.Generic;

public class Nodo
{
    public string Nombre { get; set; } //Nombre del nodo
    public Dictionary<string, string> Atributos { get; set; }
    public List<Nodo> Hijos { get; set; } // Almacenar subcategorías o elementos

    public Nodo(string nombre)
    {
        Nombre = nombre;
        Atributos = new Dictionary<string, string>(); // Guardar atributos específicos de la receta
        Hijos = new List<Nodo>();
    }

    public void AgregarHijo(Nodo hijo)
    {
        Hijos.Add(hijo);
    }

    public bool EsHoja()
    {
        return Hijos.Count == 0;
    }
}

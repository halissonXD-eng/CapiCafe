using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mobiliario 
{

    protected string Nombre;
    protected float TimepoAccion;

    public Mobiliario(string nombre, float timepoAccion)
    {
        Nombre = nombre;
        TimepoAccion = timepoAccion;
    }

    public virtual void TerminarAccion()
    {
        
    }
    
}

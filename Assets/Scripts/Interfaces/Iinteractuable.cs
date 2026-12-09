using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface Iinteractuable
{
    string Objeto { get;} //Que objeto es?
    float TiempoDeRespuesta {get;}  //Tiempo que hay que mantener el teclado

    void Interactuar(GameObject Jugador);
}

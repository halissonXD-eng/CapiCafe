using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClienteInteractuable : MonoBehaviour , Iinteractuable
{
    Cliente _cliente;
    public string NombreDelObjeto;
    public string Objeto => NombreDelObjeto;
    public float TiempodeEspera;
    public float TiempoDeRespuesta => TiempodeEspera;

    public int Dinero;
    CapsuleCollider _capsuleCollidder;

    // Start is called before the first frame update
    void Start()
    {
        _cliente = GetComponent<Cliente>();
        _capsuleCollidder = GetComponent<CapsuleCollider>();
    }

    public void EntregarComida(string Nombre)
    {
        Debug.Log(Nombre);
        _cliente._estados = Cliente.Estados.comiendo;
        GameManager.instance.SumarDinero(Dinero);

    }

    public void Interactuar(GameObject jugador)
    {
        Debug.Log("Interactuar llamado en " + name);
        EntregarComida(Objeto);
    }
}

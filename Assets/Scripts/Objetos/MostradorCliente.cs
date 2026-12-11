using Unity.VisualScripting;
using UnityEngine;

public class MostradorCliente : MonoBehaviour
{
    Mostrador _mostrador;
    BoxCollider _boxCollider;

    void Start()
    {
        _mostrador = GetComponentInParent<Mostrador>();
        _boxCollider = GetComponent<BoxCollider>();
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Cliente"))
        {
            _mostrador._Estados = Mostrador.estados.NPCEsperando;
            _mostrador._cliente = other.GetComponent<Cliente>();
        }
    }

    private void OnTriggerExit(Collider other) 
    {
        _mostrador._Estados = Mostrador.estados.Idle;
        _mostrador._cliente = null;
    }
}

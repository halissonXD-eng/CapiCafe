using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mostrador : MonoBehaviour , Iinteractuable
{
    public string NombreDelObjeto;
    public string Objeto => NombreDelObjeto;
    public float TiempodeEspera;
    public float TiempoDeRespuesta => TiempodeEspera;
    BoxCollider _boxCollider;
    public Cliente _cliente;
    public enum estados
    {
        Idle,
        Atendido,
        NPCEsperando
        
    }

    public estados _Estados;
    Renderer _render;
    public Material Aprobado, NPCEsperando , Idle;

    // Start is called before the first frame update
    void Start()
    {
        _boxCollider = GetComponent<BoxCollider>();
         _render = GetComponent<MeshRenderer>();
    }

    private void Update() {
        
        switch (_Estados)
        {
            case estados.Idle:
            StopAllCoroutines();
            _boxCollider.enabled = true;
            _render.material = Idle;

            
            break;
            
            case estados.NPCEsperando:

            _boxCollider.enabled = true;
            _render.material = NPCEsperando;

            break;

            case estados.Atendido:
            _boxCollider.enabled = false;
            _render.material = Aprobado;

            StartCoroutine(TiempoDeespera());

            break;
        }
    }

    public void AtendiendoAlCliente()
    {
        if(_cliente == null) return;

        else
        {
        Debug.Log("Cliente");

        _cliente.Pidio = true;

        _render.material = Aprobado;
        }

        
    }

    IEnumerator TiempoDeespera()
    {
        yield return new WaitForSeconds(TiempodeEspera);
        _Estados = estados.Idle;
    }

    public void Interactuar(GameObject jugador)
    {
        Debug.Log("Interactuar llamado en " + name);
        AtendiendoAlCliente();
        _Estados = estados.Atendido;
    }
}

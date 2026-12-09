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
    public enum estados
    {
        Idle,
        preparado
        
    }

    public estados _Estados;
    Renderer _render;
    public Material Aprobado, Denegado;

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
            _render.material = Denegado;

            
            break;
            case estados.preparado:
            _boxCollider.enabled = false;
            _render.material = Aprobado;

            StartCoroutine(TiempoDeespera());

            break;
        }
    }

    public void AtendiendoAlCliente(string Nombre)
    {
        Debug.Log(Nombre);
        _render.material = Aprobado;
    }

    IEnumerator TiempoDeespera()
    {
        yield return new WaitForSeconds(TiempodeEspera);
        _Estados = estados.Idle;
    }

    public void Interactuar(GameObject jugador)
    {
        Debug.Log("Interactuar llamado en " + name);
        AtendiendoAlCliente(Objeto);
        _Estados = estados.preparado;
    }
}

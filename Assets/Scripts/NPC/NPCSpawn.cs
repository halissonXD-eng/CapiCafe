using System.Collections;
using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;

public class NPCSpawn : MonoBehaviour
{
    [SerializeField] private Cliente prefab;

    [Header("Spots NPC")]

    [SerializeField] private Transform Spawn;
    [SerializeField]private Transform Recepcion;
    [SerializeField]private Transform[] Spots;  // ruta fija, se configura aquí
    [SerializeField] private int tamanoInicial = 5;
    [SerializeField] private bool puedeCrecer = true;

    private readonly Queue<Cliente> disponibles = new Queue<Cliente>();

    private void Awake()
    {
        for (int i = 0; i < tamanoInicial; i++)
            disponibles.Enqueue(Crear());
    }

    private Cliente Crear()
    {
        Cliente npc = Instantiate(prefab, transform);
        npc.Configurar(Spots,Spawn,Recepcion,this); 
        npc.gameObject.SetActive(false);
        return npc;
    }

    public Cliente Obtener(Vector3 posicion)
    {
        Cliente npc = null;

        while (disponibles.Count > 0)
        {
            var candidato = disponibles.Dequeue();
            if (!candidato.gameObject.activeSelf)
            {
                npc = candidato;
                break;
            }
        }

        if (npc == null)
        {
            if (!puedeCrecer) return null;
            npc = Crear();
        }
        // Esta parte era la que faltaba
        npc.transform.position = posicion;
        npc.gameObject.SetActive(true);
        return npc;
    }

    public void Devolver(Cliente npc)
    {
        if (!npc.gameObject.activeSelf) return;

        npc.gameObject.SetActive(false);
        disponibles.Enqueue(npc);
    }
}

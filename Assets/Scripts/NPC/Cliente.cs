using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Cliente : MonoBehaviour
{

    public float TiempoDeEspera;
    float Tiempo;
    public float TiempoComiendo;
    public float velocidad;

    public float distancia;

    [Header("Spots NPC")]

    public Transform Spawn;
    public Transform Recepcion;
    public Transform[] Spots;
    public enum Estados
    {
        Idle,
        Caminando,
        EsperandoEnRecepcion,
        EsperandoComida,
        Furioso,
        comiendo

    }
    public Estados _estados;
    Transform Asiento;
    NavMeshAgent AI;
    Transform LLendoObjetivo;
    NPCSpawn _NpcSpawn;

    bool SpawnOtro = false;

    public GameObject Taza;

    [Header("Condicionales")]
    [SerializeField] public bool Pidio = false;
    [SerializeField] public bool Comio = false;
    [SerializeField] bool Furioso = false;

    // Start is called before the first frame update
    void Start()
    {
        _estados = Estados.Idle;
        distancia = Vector3.Distance(transform.position,Recepcion.position);
        AI = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        EstadoActual();
    }

    void EstadoActual()
    {
        switch (_estados)
        {
            case Estados.Idle:
            Debug.Log("NPC: Idle");

            //Si aun no a pedido se dirijira al mostrador
            if(Pidio == false)
                    {
                        LLendoObjetivo = Recepcion;
                        _estados = Estados.Caminando;
                    }

            break;

            case Estados.Caminando:
            Debug.Log("NPC: Caminando");
            
            Taza.SetActive(false);

            if(distancia < 2)
                {
                    if(Pidio == false)
                    {
                        Tiempo = TiempoDeEspera;
                        _estados = Estados.EsperandoEnRecepcion;
                    }
                    else
                    {
                        if(Comio == false)
                        {
                             Tiempo = TiempoDeEspera;
                            _estados = Estados.EsperandoComida;
                        }
                    }
                    if(Furioso == true || Comio == true)
                    {
                        gameObject.SetActive(false);
                    }
                }
            else
                {
                    Caminando(LLendoObjetivo);
                }

            break;

            case Estados.EsperandoEnRecepcion:
            Debug.Log("NPC: Esperando En Recepcion "+ Tiempo);


            Tiempo -= Time.deltaTime;

            if(Tiempo < 0)
                {
                    _estados = Estados.Furioso;
                }

                if(Pidio == true)
                {   
                    Asiento = AleatorizarSpot();

                    CalcularDistancia(Asiento);

                    Debug.Log("NPC: Asiento ..."+ Asiento);
                    LLendoObjetivo = Asiento;

                    _estados = Estados.Caminando;
                }
            break;

            case Estados.EsperandoComida:
            Debug.Log("NPC: Esperando Comida "+ Tiempo);
            Tiempo -= Time.deltaTime;

            AparicionAleatoriaNPC(1);

            if(Tiempo < 0)
                {
                    _estados = Estados.Furioso;
                }
                else
                {
                    if(Comio == true)
                    {
                        Tiempo = TiempoComiendo;
                        _estados = Estados.comiendo;
                    }
                }
            
            break;

            case Estados.comiendo:
            Debug.Log("NPC: Comiendo " + Tiempo);
            
            Taza.SetActive(true);
            Tiempo -= Time.deltaTime;

            if(Tiempo < 0)
                {   
                    Comio = true;
                    CalcularDistancia(Spawn);
                    LLendoObjetivo = Spawn;
                    _estados =Estados.Caminando;
                    AparicionAleatoriaNPC(4);
                }
            break;

            case Estados.Furioso:
            Debug.Log("NPC: Estoy Furioso >:c");

            CalcularDistancia(Spawn);

            LLendoObjetivo = Spawn;

            Furioso = true;
            _estados = Estados.Caminando;

            break;

            default:
            break;
        }
    }

    public void Configurar(Transform[] _Ruta, Transform _Spawn, Transform _Recepcion, NPCSpawn npcSpawn)
    {
        Spots = _Ruta;
        Spawn = _Spawn;
        Recepcion = _Recepcion;
        _NpcSpawn = npcSpawn;
    }

    Transform AleatorizarSpot()
    {
        //Aleatoriza el spot donde se sentara el npc
        Asiento = Spots[Random.Range(0,Spots.Length)];

        return Asiento;
    }

    void CalcularDistancia(Transform _LLendoObjetivo)
    {
        distancia = Vector3.Distance(transform.position,_LLendoObjetivo.position);
    }

    void Caminando(Transform _LLendoObjetivo)
    {
        CalcularDistancia(_LLendoObjetivo);

        AI.destination = _LLendoObjetivo.position;

        AI.speed = velocidad;
    }

    public void Teletransportar(Vector3 posicion)
{
    if (AI != null)
        AI.Warp(posicion);
    else
        transform.position = posicion;
}

    void OnEnable()
    {
        SpawnOtro = false;
        Tiempo = 0;
        Pidio = false;
        Comio = false;
        Furioso = false;
    }
    void OnDisable()
    {
        _NpcSpawn.Devolver(this);
    }

    void AparicionAleatoriaNPC(int Numero)
    {
        // El numero 4 es para que siempre aparezca otro npc en el cafe
        int NumeroAleatorio = Random.Range(1,3);

        if(SpawnOtro == false && NumeroAleatorio == 3 || Numero == 4)
        {
            _NpcSpawn.Obtener(Spawn.position);
            SpawnOtro = true;
        }
        
    }
}

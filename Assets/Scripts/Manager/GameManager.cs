using UnityEngine.SceneManagement;
using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;
using UnityEngine.AI;

public class GameManager : MonoBehaviour
{
    public int Dias = 0;
    public int Dinero;
    public static GameManager instance;
    public Fader _fader;
    [SerializeField] TMP_Text DineroUI;

    [SerializeField] TMP_Text RelogUI;

    [SerializeField] NPCSpawn _Npcspawn;
    [SerializeField] Transform NpcSpawnSpot;
    [SerializeField] TMP_Text UiFInalDia,UifinalDinero;

    [SerializeField] GameObject MenuFInal;

    bool PrimerCliente = false;
    public bool EscenarioJuego = false;

    GameClock _gameclock;

    public enum Escenario
    {
        MenuInicial,
        Juego
    }
    public Escenario escena;
    private void Awake() 
    {
        if(instance == null)
        {
            instance = this;
        }    
        else
        {
            Destroy(this);
        }
        DontDestroyOnLoad(this);
    }
    void Start()
    {   
        if(_fader == null)
        _fader = GameObject.Find("Fade").GetComponent<Fader>();
    }

    void Update()
    {
        Estados();
    }

    void Estados()
    {
        switch (escena)
        {
            case Escenario.MenuInicial:

            EscenarioJuego = false;
            break;

            case Escenario.Juego:
        
            if(EscenarioJuego == false)
                {
                    //Busca todos los textos
                    UiFInalDia = GameObject.Find("DiaF").GetComponent<TMP_Text>();
                    UifinalDinero = GameObject.Find("NumeroDineroF").GetComponent<TMP_Text>();
                    DineroUI = GameObject.Find("NumeroDInero").GetComponent<TMP_Text>();
                    RelogUI = GameObject.Find("Tiempo").GetComponent<TMP_Text>();

                    //busca GAmeobjetic y demas
                    _fader = GameObject.Find("Fade").GetComponent<Fader>();
                    _Npcspawn = GameObject.Find("NPCPooling").GetComponent<NPCSpawn>();
                    NpcSpawnSpot = GameObject.Find("SpawnNPC").GetComponent<Transform>();
                    MenuFInal = GameObject.Find("FinalizacionDIa");
                    MenuFInal.SetActive(false);

                    EscenarioJuego = true;
                    
                }
                if(EscenarioJuego == false) return;

                if(RelogUI.text == "06:10" && PrimerCliente == false)
                {
                    Debug.Log("llave de adceso primera vez");
                    _Npcspawn.Obtener(NpcSpawnSpot.position);

                    PrimerCliente = true;
                }

                if(RelogUI.text == "08:00" || Dinero == 50)
                {
                    terminarDia();
                }
                
            break;
            default:

            break;
        }
    }


    public void EmpezarDia()
    {
        Dinero = 0;

        if(RelogUI == null) RelogUI = RelogUI = GameObject.Find("Tiempo").GetComponent<TMP_Text>();
        RelogUI.text = "06:00";
        Time.timeScale = 1f;
        MenuFInal.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        PrimerCliente = false;
        CambiarDia();
    }

    void terminarDia()
    {
        UiFInalDia.text = Dias.ToString();
        UifinalDinero.text = Dinero.ToString();
        Time.timeScale = 0f;
        MenuFInal.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
    }

    public void CambiarDia()
    {
        Dias += 1; 
    }

    public void SumarDinero(int _Dinero)
    {
        Dinero += _Dinero;
        DineroUI.text = Dinero.ToString();
    }

    //Funciones que cambian el escenario

    public void CambioEscena(int Escena)
    {
        SceneManager.LoadScene(Escena);
        escena = (Escenario)Escena;
    }

    //este srive para cuando se carga la escena el tiempo vuelva a la velocidad normal
    public void CambioEscenaTiempo(int Escena)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(Escena);
        escena = (Escenario)Escena;
    }

    public void CambiarEscenaConFade(int escena)
    {
        StartCoroutine(CambioFade(escena));
    }

    public IEnumerator CambioFade(int Escena)
    {
        _fader.FadeIn(0.8f);
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(Escena);
        escena = (Escenario)Escena;
    } 

    public void ExitGame()
    {
        Application.Quit();
    }
}

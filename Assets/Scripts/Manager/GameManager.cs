using UnityEngine.SceneManagement;
using UnityEngine;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int Dias = 1;
    public int Dinero;
    public static GameManager instance;

    public Fader _fader;
    [SerializeField] TMP_Text DineroUI;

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
        EmpezarDia();
    }

    void EmpezarDia()
    {
        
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
    }

    //este srive para cuando se carga la escena el tiempo vuelva a la velocidad normal
    public void CambioEscenaTiempo(int Escena)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(Escena);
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
    } 

    public void ExitGame()
    {
        Application.Quit();
    }
}

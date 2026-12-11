using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;

public class PlayerInteractor : MonoBehaviour 
{
    PlayerController _playercontroller;
    private Iinteractuable Interaccion;
    public TextMeshProUGUI Temporizador;
    float TiempoPresionado;
    bool EstaInteractuando;

    private void Start() 
    {
        _playercontroller = GetComponentInParent<PlayerController>();
    }
    private void Update() 
    {
        if(Interaccion == null || !Input.GetKey(KeyCode.E))
        {
            ReinicarTiempo();
            return;
        }

        if (EstaInteractuando) return;

         _playercontroller.currentState = PlayerController.playerState.dontMove;
        TiempoPresionado += Time.deltaTime;

        float secundero = Mathf.FloorToInt(TiempoPresionado % 60);

        Debug.Log("Segundos"+ secundero);

        Temporizador.text = string.Format("{0:00}",secundero);

        if(TiempoPresionado >= Interaccion.TiempoDeRespuesta)
        {
            if(Interaccion.Objeto == "Cafetera")
            {
                _playercontroller.LlevandoTaza = true;
                _playercontroller.ActivarDesactivarTaza(_playercontroller.LlevandoTaza);
            }

            if(Interaccion.Objeto == "Cliente")
            {
                _playercontroller.LlevandoTaza = false;
                _playercontroller.ActivarDesactivarTaza(_playercontroller.LlevandoTaza);
            }

            IntentarInteractuar();
            EstaInteractuando = true;
            _playercontroller.currentState = PlayerController.playerState.Idle;
        }

    }

    void ReinicarTiempo()
    {
        _playercontroller.currentState = PlayerController.playerState.Idle;
        TiempoPresionado = 0f;
        EstaInteractuando = false;
        Temporizador.text = string.Format("{0:00}",0f);
    }

    private void OnTriggerEnter(Collider other) 
    {
        if(other.TryGetComponent(out Iinteractuable _interactuable))
            Interaccion = _interactuable;
    }

    private void OnTriggerExit(Collider other) 
    {
        if(other.TryGetComponent(out Iinteractuable _interactuable))
            Interaccion = null;
    }

    public void IntentarInteractuar()
    {   
        Interaccion?.Interactuar(gameObject);
    }

}

using System;
using UnityEngine;

/// <summary>
/// Tipos de bebida que sabe preparar la cafetera.
/// </summary>
public enum TipoBebida
{
    Espresso,
    Americano,
    Grande
}

/// <summary>
/// Receta de una bebida. [Serializable] hace que aparezca editable en el Inspector.
/// </summary>
[Serializable]
public class Receta
{
    public TipoBebida tipo;
    public int aguaMl;
    public int cafeG;
}

/// <summary>
/// Cafetera con depósitos de agua y café.
/// Conceptos: encapsulamiento, propiedades, eventos.
/// </summary>
public class Cafetera1 : MonoBehaviour
{
    [Header("Capacidades")]
    [SerializeField] private int capacidadAguaMl = 1000;
    [SerializeField] private int capacidadCafeG = 200;

    [Header("Recetas (editables en el Inspector)")]
    [SerializeField] private Receta[] recetas =
    {
        new Receta { tipo = TipoBebida.Espresso,  aguaMl = 30,  cafeG = 8  },
        new Receta { tipo = TipoBebida.Americano, aguaMl = 200, cafeG = 8  },
        new Receta { tipo = TipoBebida.Grande,    aguaMl = 350, cafeG = 15 },
    };

    // Estado interno: privado, solo se lee desde fuera con propiedades.
    private int aguaMl;
    private int cafeG;
    private bool encendida;

    public int AguaMl => aguaMl;
    public int CafeG => cafeG;
    public bool Encendida => encendida;

    // Evento: otros objetos pueden suscribirse (por ejemplo, para animaciones o sonidos).
    public event Action<TipoBebida> BebidaPreparada;

    public void Encender()
    {
        encendida = true;
        Debug.Log($"[{name}] Cafetera encendida.");
    }

    public void Apagar()
    {
        encendida = false;
        Debug.Log($"[{name}] Cafetera apagada.");
    }

    public void LlenarAgua(int cantidadMl)
    {
        if (cantidadMl <= 0) return;
        aguaMl = Mathf.Min(aguaMl + cantidadMl, capacidadAguaMl);
        Debug.Log($"Agua en depósito: {aguaMl} ml");
    }

    public void AgregarCafe(int cantidadG)
    {
        if (cantidadG <= 0) return;
        cafeG = Mathf.Min(cafeG + cantidadG, capacidadCafeG);
        Debug.Log($"Café en depósito: {cafeG} g");
    }

    /// <summary>
    /// Revisa si se puede preparar la bebida. Si no, devuelve el motivo.
    /// </summary>
    public bool PuedePreparar(TipoBebida tipo, out string motivo)
    {
        motivo = "";

        Receta receta = BuscarReceta(tipo);
        if (receta == null)
        {
            motivo = $"No existe la receta de {tipo}.";
            return false;
        }
        if (!encendida)
        {
            motivo = "La cafetera está apagada.";
            return false;
        }
        if (aguaMl < receta.aguaMl)
        {
            motivo = "Falta agua.";
            return false;
        }
        if (cafeG < receta.cafeG)
        {
            motivo = "Falta café.";
            return false;
        }
        return true;
    }

    public bool Preparar(TipoBebida tipo)
    {
        if (!PuedePreparar(tipo, out string motivo))
        {
            Debug.LogWarning($"No se pudo preparar {tipo}: {motivo}");
            return false;
        }

        Receta receta = BuscarReceta(tipo);
        aguaMl -= receta.aguaMl;
        cafeG -= receta.cafeG;

        Debug.Log($"☕ Preparando {tipo}...");
        BebidaPreparada?.Invoke(tipo);   // avisa a quien esté escuchando
        return true;
    }

    private Receta BuscarReceta(TipoBebida tipo)
    {
        foreach (Receta r in recetas)
        {
            if (r.tipo == tipo) return r;
        }
        return null;
    }

    public override string ToString()
    {
        string estado = encendida ? "encendida" : "apagada";
        return $"Cafetera {name} ({estado}) - agua: {aguaMl} ml, café: {cafeG} g";
    }
}

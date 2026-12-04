using UnityEngine;

public class AbrirPaneles : MonoBehaviour
{
    //Bloque de variables
    public bool estaEncendido = false; // = significa asignación
    public GameObject panelOpciones;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Me aseguro de que las variables empiezan en el estado en el que deberían
        estaEncendido = false;
        panelOpciones.SetActive(false);
    }

    public void funcionAbrirPaneles()
    {
        if(estaEncendido == false) // ==significa comparación
        {
            //Cambio el valor del booleano a true
            estaEncendido = true;
            //Tiro mensaje de que he encendido el panel
            Debug.Log("esta encedido");
            //Encender panel
            panelOpciones.SetActive(true);
            

        }
        else //Aquí entra cuando no se cumple la condición de if
        {
            //Cambio el valor del booleano a false
            estaEncendido = false;
            //Tiro mensaje de que he apagado el panel
            Debug.Log("esta apagado");
            //apagar panel
            panelOpciones.SetActive(false);
        }
    }
}

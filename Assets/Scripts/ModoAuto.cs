using UnityEngine;
using System.Collections;
public class ModoAuto : MonoBehaviour
{


    //Bloque de variables 
    public GameObject[] BloquesColores;
    private bool flag;
    private Coroutine miCorrutina;

    //Corrutina
    private IEnumerator CorrutinaRotarAutomatico()
    {
        CambiarArojo();
        yield return new WaitForSeconds(2.5f);
        CambiarAamarillo();
        yield return new WaitForSeconds(2.5f);
        CambiarAverde();
        yield return new WaitForSeconds(2.5f);
        //cambio el flag para poder volver a entrar a la condición
        flag = false;
        RotarAutomático();

    }
    //Función que llama a la corrutina
    public void RotarAutomático()
    {
        //compruebo el flag
        if (flag == false)
        {
            //cambio el flag para evitar entradas repetidas
            flag = true;
            miCorrutina = StartCoroutine(CorrutinaRotarAutomatico());
        }
    }

    public void DetenerCorrutinas()
    {
        //Detiene todas las corrutinas que estén activas en la escena
        StopAllCoroutines();
    }

    public void DetenerUnaCorrutina()
    {
        //Detiene la corrutina que le he especificado, en este caso miCorrutina
        StopCoroutine(miCorrutina);
        //Buena practica
        miCorrutina = null;
    }


    public void CambiarArojo()
    {
        //enciendo el indice 0 del array de bloques, que es el rojo 
        BloquesColores[0].SetActive(true);
        //Apago los indices 1 y 2 del array de bloques, que son el amarillo y el verde
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(false);
    }
    public void CambiarAamarillo()
    {
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(true);
        BloquesColores[2].SetActive(false);
    }
    public void CambiarAverde()
    {
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(true);
    }
}
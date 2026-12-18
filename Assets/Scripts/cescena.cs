using UnityEngine;
using UnityEngine.SceneManagement;

public class cescena : MonoBehaviour
{
    //Esta es la función que hace que vayas a la escena de gameplay
    public void IrMenu()
    {
        SceneManager.LoadScene("nose"); //esta es la llamada que carga la escena gameplay
    }
    public void Irgameplay()
    {
        SceneManager.LoadScene("gameplay"); //esta es la llamada que carga la escena gameplay
    }
}

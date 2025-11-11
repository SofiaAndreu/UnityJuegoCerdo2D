using UnityEngine;

//SCRIPT CameraFollow - Hace que la cámara siga al personaje jugador
public class CameraFollow : MonoBehaviour
{
    public Transform target; //Objeto que la cámara seguirá (Player/Jugador)

    //LateUpdate se ejecuta después de Update.
    private void LateUpdate()
    {
        //Copia la posición X e Y del objetivo, pero mantiene la Z original de la cámara.
        //Esto evita que la cámara se acerque o aleje, manteniendo la profundidad
        transform.position = new Vector3(target.position.x, target.position.y, transform.position.z);
    }
}
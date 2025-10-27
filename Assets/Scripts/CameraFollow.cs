using UnityEngine;

 //SCRIPT CameraFollow - SEGUIMIENTO DE CAMARA
public class CameraFollow : MonoBehaviour
{
    public Transform target; //Transform para objeto que sigue la cámara
    private void LateUpdate()
    {
        //Toma las coordenadas X e Y del objeto a seguir (Player), mantiene la Z para conservar distancia/profundidad
        transform.position = new Vector3(target.position.x, target.position.y, transform.position.z);
    }
}
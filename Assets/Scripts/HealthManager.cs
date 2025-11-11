using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//SCRIPT HealthManager - Gestiona el sistema de vidas del jugador y la interfaz de corazones
public class HealthManager : MonoBehaviour
{
    public int health = 3; //Numero de vidas totales - 3 iniciales
    public int maxHealth = 3; //Maximo de vidas posibles
    public Image[] hearts; //Array de imagenes - Corazones/Vidas
    public Sprite fullHeart; //Corazón relleno - vida disponible
    public Sprite emptyHeart; //Corazón vacío - vida perdida
    

    void Update()
    {
        //Verificar que las VIDAS no superen el MÁX. permitido
        if (health > maxHealth)
        {
            health = maxHealth;
        }

        //Actualizacion corazones interfaz
        foreach (Image img in hearts) //Recorrer array imagenes
        {
            img.sprite = emptyHeart; //se vacían todos los corazones
        }
        for (int i = 0; i < health; i++) //llena solo los corazones correspondientes a las vidas actuales
        {
            hearts[i].sprite = fullHeart; //corazon lleno por vida
        }
    }
}
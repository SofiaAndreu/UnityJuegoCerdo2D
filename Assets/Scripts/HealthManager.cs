using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//SCRIPT HealthManager - SISTEMA DE VIDAS
public class HealthManager : MonoBehaviour
{
    public int health = 3; //Numero de vidas - 3 iniciales
    public int maxHealth = 3; //Maximo de vidas posibles
    public Image[] hearts; //Array de imagenes - Corazones/Vidas
    public Sprite fullHeart; //Corazón relleno - vida disponible
    public Sprite emptyHeart; //Corazón vacío - vida perdida
    //----------------------------------------------------------------------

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
            img.sprite = emptyHeart; //corazones vacíos
        }
        for (int i = 0; i < health; i++) //itera de 0 a i< que salud actual
        {
            hearts[i].sprite = fullHeart; //corazon lleno por vida
        }
    }
}

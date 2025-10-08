using System;
using UnityEngine;

[Serializable]
public class User : MonoBehaviour
{
    public int id;
    public string nombre;
    public int edad;

    public User(int id, string nombre, int edad)
    {
        this.id = id;
        this.nombre = nombre;
        this.edad = edad;
    }
}

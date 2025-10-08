using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UserManager : MonoBehaviour
{
    public static UserManager Instance;
    private List<User> usuarios = new List<User>();
    private int nextId = 1;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public User AñadirUsuario(string nombre, int edad)
    {
        User nuevo = new User(nextId++, nombre, edad);
        usuarios.Add(nuevo);
        return nuevo;
    }

    public List<User> ObtenerTodos()
    {
        return new List<User>(usuarios);
    }

    public User BuscarPorId(int id)
    {
        return usuarios.FirstOrDefault(u => u.id == id);
    }

    public List<User> UsuariosDeMayorEdad()
    {
        if (usuarios.Count == 0) return new List<User>();
        int maxEdad = usuarios.Max(u => u.edad);
        return usuarios.Where(u => u.edad == maxEdad).ToList();
    }

    public void EliminarUsuario(int id)
    {
        usuarios.RemoveAll(u => u.id == id);
    }
}

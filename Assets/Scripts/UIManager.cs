using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class UIManager : MonoBehaviour
{
    [Header("Entradas")]
    public TMP_InputField inputNombre;
    public TMP_InputField inputEdad;
    public TMP_InputField inputBuscarID;

    [Header("UI de Listado")]
    public Transform contenedorLista;
    public GameObject prefabUsuario;

    [Header("Mensajes")]
    public TMP_Text mensajeTemporal;

    [Header("Eliminar")]
    public Slider barraProgreso;

    private void Start()
    {
        ActualizarLista();
        mensajeTemporal.text = "";
        barraProgreso.gameObject.SetActive(false);
    }

    public void BotonAñadir()
    {
        if (string.IsNullOrWhiteSpace(inputNombre.text))
        {
            MostrarMensaje("Nombre vacío");
            return;
        }

        if (!int.TryParse(inputEdad.text, out int edad))
        {
            MostrarMensaje("Edad inválida");
            return;
        }

        User nuevo = UserManager.Instance.AñadirUsuario(inputNombre.text, edad);
        MostrarMensaje($"Usuario {nuevo.nombre} añadido (ID: {nuevo.id})");
        ActualizarLista();

        inputNombre.text = "";
        inputEdad.text = "";
    }

    public void BotonBuscar()
    {
        if (!int.TryParse(inputBuscarID.text, out int id))
        {
            MostrarMensaje("ID inválido");
            return;
        }

        User u = UserManager.Instance.BuscarPorId(id);
        if (u == null)
            MostrarMensaje("Usuario no encontrado");
        else
            MostrarMensaje($"{u.nombre}, {u.edad} años (ID {u.id})");
    }

    public void BotonMayorEdad()
    {
        List<User> mayores = UserManager.Instance.UsuariosDeMayorEdad();
        if (mayores.Count == 0)
        {
            MostrarMensaje("No hay usuarios registrados");
            return;
        }

        string nombres = string.Join(", ", mayores.Select(u => $"{u.nombre} ({u.edad})"));
        MostrarMensaje($"Usuario(es) de mayor edad: {nombres}");
    }

    public void BotonEliminar()
    {
        if (!int.TryParse(inputBuscarID.text, out int id))
        {
            MostrarMensaje("ID inválido");
            return;
        }

        StartCoroutine(EliminarConRetardo(id));
    }

    private IEnumerator EliminarConRetardo(int id)
    {
        barraProgreso.gameObject.SetActive(true);
        barraProgreso.value = 0;

        for (float t = 0; t < 3; t += Time.deltaTime)
        {
            barraProgreso.value = t / 3f;
            yield return null;
        }

        UserManager.Instance.EliminarUsuario(id);
        barraProgreso.gameObject.SetActive(false);
        MostrarMensaje("Usuario eliminado");
        ActualizarLista();
    }

    private void ActualizarLista()
    {
        foreach (Transform child in contenedorLista)
            Destroy(child.gameObject);

        foreach (User u in UserManager.Instance.ObtenerTodos())
        {
            GameObject item = Instantiate(prefabUsuario, contenedorLista);
            item.GetComponentInChildren<TMP_Text>().text = $"ID: {u.id} - {u.nombre} ({u.edad} años)";
        }
    }

    private void MostrarMensaje(string texto)
    {
        StopAllCoroutines();
        StartCoroutine(MostrarMensajeTemporal(texto));
    }

    private IEnumerator MostrarMensajeTemporal(string texto)
    {
        mensajeTemporal.text = texto;
        yield return new WaitForSeconds(2.5f);
        mensajeTemporal.text = "";
    }
}

using UnityEngine;

public class Cámara : MonoBehaviour
{
    public GameObject Jugador;

    public Vector3 distanciaRelativa;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       transform.position = Jugador.transform.position;
    }

    void LateUpdate()
    {
        if (Jugador != null)
        {
            transform.position = Jugador.transform.position + distanciaRelativa;

            transform.LookAt(Jugador.transform);
        }
    }
}

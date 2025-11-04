using UnityEngine;
using TMPro;
using System.Runtime.CompilerServices;

public class Movimiento : MonoBehaviour
{
    public int vida = 10;
    public float daño = 20f;
    public bool salto = false;
    public string personajeDice = "Hola como estás";

    public float velocidad = 5f;
    public float velocidadSalto = 5f;

    private int contadorItems = 0;
    public TextMeshProUGUI textoUI;
    public Rigidbody rb;
    public bool enSuelo = true;
    public float sensibilidadRaton = 10f;
    public TextMeshProUGUI mensajeFinal;

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
        {
            enSuelo = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
        {
            enSuelo=true;
        }
    }

  

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("He tocado a: Moneda" + other.name);

        if (other.CompareTag("Moneda"))
        {
            Destroy(other.gameObject);

            contadorItems++;
            textoUI.text = "Monedas: " + contadorItems;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        float ratonX = Input.GetAxis("Mouse X") * sensibilidadRaton;
        transform.Rotate(0, ratonX, 0);




        if (Input.GetKeyDown(KeyCode.Space) && enSuelo == true)
        {
            GameObject.Find("Jugador").GetComponent<Rigidbody>();
            rb.AddForce(Vector3.up * velocidadSalto, ForceMode.Impulse);
        }




       

      else if (Input.GetKey(KeyCode.W))

        {

            //Debug.Log("Mover Arriba");

            transform.Translate(Vector3.forward * velocidad * Time.deltaTime);

        }

        else if (Input.GetKey(KeyCode.S))
        {

            //Debug.Log("Mover abajo");

            transform.Translate(Vector3.back * velocidad * Time.deltaTime);


        }

        else if (Input.GetKey(KeyCode.D))

        {

            //Debug.Log("Mover derecha");

            transform.Translate(Vector3.right * velocidad * Time.deltaTime);

        }

        else if (Input.GetKey(KeyCode.A))

        {

            //Debug.Log("Mover Izquierda");

            transform.Translate(Vector3.left * velocidad * Time.deltaTime);

        }

     

        if (contadorItems >= 10)
        {
            mensajeFinal.gameObject.SetActive(true);
            mensajeFinal.text = "¡Has ganado!, ¡hurra!";
        }

        

    }
}


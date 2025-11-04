using UnityEngine;

public class Maquinadeestados : MonoBehaviour
{

    public Animator anim;
    public bool paradoScript = true;
    public bool andarScript = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        anim.SetBool("Parado", true);
        anim.SetBool("Andar", false);

        if (Input.GetKey(KeyCode.D))
        {


            anim.SetBool("Parado", false);
            anim.SetBool("Andar", true);

        }

        else if (Input.GetKey(KeyCode.A))
        {


            anim.SetBool("Parado", false);
            anim.SetBool("Andar", true);
        }

        else if (Input.GetKey(KeyCode.W))
        {


            anim.SetBool("Parado", false);
            anim.SetBool("Andar", true);
        }

        else  if (Input.GetKey(KeyCode.S))
        {


            anim.SetBool("Parado", false);
            anim.SetBool("Andar", true);
        }

    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed;
    private Rigidbody rb;
    public Transform particulas;
    private ParticleSystem systemaParticulas;

    private Vector3 posicion;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody> ();
        systemaParticulas = particulas.GetComponent<ParticleSystem>();
        systemaParticulas.Stop();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //Update is called before doing physics calculations
    void FixedUpdate(){
        float moveHorizontal = Input.GetAxis ("Horizontal");
        float moveVertical = Input.GetAxis ("Vertical");

        Vector3 movimiento = new Vector3 (moveHorizontal, 0.0f, moveVertical);

        rb.AddForce (movimiento * speed);
    }
    //Collision Function
    void OnTriggerEnter(Collider other){
        
        if (other.gameObject.CompareTag("Recolectable")){
            other.gameObject.SetActive(false);
            //Alternativa optimizada para desaparecer los reclectables
            //Usar Destroy(other.gemaObject);
        } else{
            //El objeto no es recolectable
        }
    }
}

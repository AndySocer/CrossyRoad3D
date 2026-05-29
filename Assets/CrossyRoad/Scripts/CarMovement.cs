using UnityEngine;

public class CarMovement : MonoBehaviour
{
  
  [SerializeField] private float speed = 5f; //Velocidad de movimiento del carro
  [SerializeField] private int xMax = 20; //Posiucion en X que el carro se destuiye
  private void Update()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;

        if(transform.position.x > xMax)
        {
            Destroy(gameObject); //Destruye el carro
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Debug.Log("El jugador ha sido atropellado por el carro, GAME OVER");
            Time.timeScale = 0f;
        }
    }
}

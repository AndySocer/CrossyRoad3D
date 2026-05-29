using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
//   [SerializeField] private float speed = 5f;

//   void Update()
//     {
//         float horizontalInput = Input.GetAxis("Horizontal");
//         float verticalInput = Input.GetAxis("Vertical");

//         Vector3 direction = new Vector3(horizontalInput, 0, verticalInput);
//         transform.position += direction * speed * Time.deltaTime; //
//     }

    [SerializeField] private float stepSize = 1f;
    [SerializeField] private float rayDistance = 1f; //Distancia del rayo para detectar colisiones

    //Parametro =  direccion a la que vamos a mover
    private void Move(Vector3 direction)
    {
        if(canMove(direction))
        {
            transform.position += direction * stepSize; //nueva posicion del jugador
        } //Si no podemos movernos en esa direccion, no hacemos nada
    }
    private bool canMove(Vector3 direction)
    {
        Ray ray = new Ray(transform.position, direction); //Crear un rayo desde la posicion del jugador en la direccion que queremos movernos

        if(Physics.Raycast(ray, rayDistance, ~0, QueryTriggerInteraction.Ignore))
        {
            return false; //Si el rayo colisiona con algo, no podemos movernos en esa direccion
        }

        return true; // Si el rayo no colisiona con nada, podemos movernos en esa direccion
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            Move(Vector3.forward); //Mover hacvia adelante
        }
         if(Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            Move(Vector3.back); //Mover hacvia adelante
        }
         if(Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            Move(Vector3.left); //Mover hacvia adelante
        }
         if(Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            Move(Vector3.right); //Mover hacvia adelante
        }
    }
}

using UnityEngine;

public class CamaraFollow : MonoBehaviour
{
    [SerializeField] private Transform target; //Objeto que vamos a seguir
    [SerializeField] private Vector3 offset = new Vector3(0,8,-10); //Distancia de la cámara al objetivo

    void LateUpdate()
    {
        if(target == null)
        {
            Debug.LogError("target is null");
            return;
        }

        transform.position = target.position + offset; //Nueva posición de la cámara
    }
}

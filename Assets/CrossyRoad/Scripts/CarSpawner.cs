using UnityEngine;

public class CarSpawner : MonoBehaviour
{
    [SerializeField] private GameObject carPrefab;
    [SerializeField] private float spawnTime = 2f; //Tiempo de spawn entre carros

    void Start()
    {
        InvokeRepeating("SpawnCar", 0f, spawnTime); //Lama SpawnCar multiples veces
                                                    //Primero; Nombre del metodo a llamar
                                                    //Segundo; cuando empieza a llamar
                                                    // Tercero; cada cuanto tiempo lo va a llamar
    }
    private void SpawnCar()
    {
        Instantiate(carPrefab, transform.position, transform.rotation);
    }
}

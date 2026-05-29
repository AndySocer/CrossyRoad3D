using UnityEngine;

public class LoseCondition : MonoBehaviour
{
     [SerializeField] private GameObject losePanel;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Carro"))
        {
            Debug.Log("El jugador ha sido atropellado por el carro, GAME OVER");
            Time.timeScale = 0f;

            losePanel.SetActive(true);
        }
    }
}

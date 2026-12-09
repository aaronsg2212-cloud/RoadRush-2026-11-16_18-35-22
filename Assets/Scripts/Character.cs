using UnityEngine;

public class Character : MonoBehaviour {
  [SerializeField] private GameManager gameManager;
  [SerializeField] private GameObject character;

  private void OnCollisionEnter(Collision collision) {
    
    // Solo colisionamos con los vehiculos si no hemos chocado con uno ya.
    if (collision.gameObject.CompareTag("Vehicle") && character.activeSelf) {
      // desactivamos el modelo del personaje para que no se vea que choca con el vehiculo.
      character.SetActive(false);

      // avisamos al gameManager (script) que el personaje ha chocado con un vehiculo.
      gameManager.PlayerCollision();
    }
  }

  public void Reset() {
    // rehabilitamos el modelo del personaje para que se vea que esta vivo de nuevo.
    character.SetActive(true);
  }

}


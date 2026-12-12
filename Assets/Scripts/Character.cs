using UnityEngine;

public class Character : MonoBehaviour {
  [SerializeField] private GameManager gameManager;
  [SerializeField] private GameObject character;

  private void OnCollisionEnter(Collision collision) {
    
    // Solo colisionamos con los vehiculos si no hemos chocado con uno ya.
    if (collision.gameObject.CompareTag("Vehicle") && character.activeSelf) {
      //ahora la muerte se gestiona en el metodo "Kill", al que le pasamos el punto exacto del choque.
      Kill(collision.GetContact(0).point);
    }
  }

  //metodo publico para poder matar al personaje desde otros scripts (por ejemplo desde el GameManager si retrocede demasiado).
  //"collisionPoint" no se usa de momento (sin particulas), pero lo mantenemos para que coincida con la llamada del GameManager.
  //asi en un futuro podria implementar un efecto de particulas al morir. Pero por decision propia he decidido no hacerlo ya que es demasiado complejo y no aporta nada al juego.
  public void Kill(Vector3 collisionPoint) {
    // desactivamos el modelo del personaje para que no se vea que choca con el vehiculo.
    character.SetActive(false);

    // avisamos al gameManager (script) que el personaje ha chocado con un vehiculo.
    gameManager.PlayerCollision();
  }

  public void Reset() {
    // rehabilitamos el modelo del personaje para que se vea que esta vivo de nuevo.
    character.SetActive(true);
  }

}
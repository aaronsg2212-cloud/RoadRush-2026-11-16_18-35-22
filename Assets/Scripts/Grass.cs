using System.Collections.Generic;
using UnityEngine;

public class Grass : MonoBehaviour {
  [SerializeField] private Transform treePrefab;

  public HashSet<int> Init(float z) {
    // colocacion de objetos
    transform.position = new Vector3(0, 0, z);

    // colocacion de objetos siempre en la zona "prohibida" de -6 a 6, para que no se pisen entre ellos
    HashSet<int> locations = new() { -6, 6 };

    // Añadir obstaculos aleatorios
    int numTrees = Random.Range(1, 5);

    for (int i = 0; i < numTrees; i++) {
      // creacion de un nuevo objeto de arbol
      Transform tree = Instantiate(treePrefab, transform);

      // colocarlo en una posicion aleatoria, pero que no se pise con otro objeto
      int xPos = Random.Range(-5, 6);
      tree.position = new Vector3(xPos, 0.2f, z);

      // añadir la posicion a la lista de posiciones ocupadas
      locations.Add(xPos);
    }

    return locations;
  }
}

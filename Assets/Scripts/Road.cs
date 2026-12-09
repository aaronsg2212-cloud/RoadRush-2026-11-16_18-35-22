using System.Collections.Generic;
using UnityEngine;

public class Road : MonoBehaviour {
  [SerializeField] private List<Rigidbody> vehicles;

  private int direction = 1;
  private float speed = 1f;
  private List<Rigidbody> spawnedVehicles = new();

  public HashSet<int> Init(float z) {
    // Posicionamos la carretera en el eje z.
    transform.position = new Vector3(0, 0, z);

    // Escojemos de forma random hacia que direccion se moveran los vehiculos. 1 = derecha, -1 = izquierda
    direction = 2 * Random.Range(0, 2) - 1;

    // seleccionamos la velocidad. Los hacemos mas rapidos a medida que avanzamos.
    float minSpeed = Mathf.Lerp(1f, 5f, z / 500f);
    float maxSpeed = Mathf.Lerp(5f, 10f, z / 500f);
    speed = Random.Range(minSpeed, maxSpeed);

    
    //seleccionamos tanto que tipo de vehiculo, cuantos vehiculos y la distancia entre ellos de forma aleatoria.
    int idx = Random.Range(0, vehicles.Count);
    int vehicleCount = Random.Range(1, 5);
    float gap = Random.Range(2f, 6f);

    
    //creamos los vehiculos en la carretera con un espacio entre ellos.
    for (int i = 0; i < vehicleCount; i++) {
      Rigidbody vehicle = Instantiate(
        vehicles[idx], 
        new Vector3((i * gap) * -direction, 0.1f, z), 
        Quaternion.Euler(0f, 90 * direction, 0f), 
        transform
      );
      spawnedVehicles.Add(vehicle);
    }

    
    //el unico obstaculo es el que esta fuera del area jugable.
    return new() { -6, 6 };
  }

  private void FixedUpdate() {
    //Movimiento de los vehúclos
    foreach (Rigidbody vehicle in spawnedVehicles) {
      
      //Movimiento a lo largo de la carretera
      Vector3 moveAmount = new(speed * direction * Time.fixedDeltaTime, 0f, 0f);
      vehicle.MovePosition(vehicle.position + moveAmount);

      
      //movimiento de lso vehiculos al salir del campo de vision de la camara.
      Vector3 pos = vehicle.position;
      if ((direction > 0) && (pos.x > 12)) {
        pos.x = -12;
        vehicle.position = pos;
      } else if ((direction < 0) && (pos.x < -12)) {
        pos.x = 12;
        vehicle.position = pos;
      }
    }
  }
}

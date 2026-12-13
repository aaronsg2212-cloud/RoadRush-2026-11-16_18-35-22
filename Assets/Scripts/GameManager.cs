/*
 * GameManager.cs
 * 
 * Este script se encarga de gestionar el estado del juego, incluyendo la posición del personaje y la entrada del jugador.
 * 
 * Todo este proyecto ha sido desarrollado por: Aaron Sabaté Guillén
 * Fuentes de ayuda utilizadas: Principalmente Tutoriales de unity de youtube i otros donde se recrea este mismo juego., repositorios de github de proyectos externos, documentacion oficial,
 * solucion de errores "extrañós", dudas, agilización de algunos procesos i busquedas de información con IA.
 * Modelos 3d opensource. (Si da tiempo se sustituiran por modelos propios o otros diferentes)
*/

/*
Datos de C# importantes:
Coroutines: Son funciones que permiten ejecutar código de manera asíncrona, es decir, que pueden pausar su ejecución y reanudarla en un momento posterior. 
SerializeField: Es un atributo que permite que una variable privada sea visible y editable en el Inspector de Unity. Esto es útil para ajustar parámetros del juego sin tener que modificar el código.
Header: Permite agrupar variables en el inspector de unity con un nombre identificativo. Sirve para mantener una buena organización.
*/

//rutinas animaciones, movimiento
using System.Collections;
//colecciones genericas (List, HashSet...)
using System.Collections.Generic;
//colecciones genericas de unity
using UnityEngine;

//inputs del jugador
using UnityEngine.InputSystem;

//para cambiar de escena (volver al menu)
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour {
  [Header("Game objects")]
  [SerializeField] private Transform character;
  [SerializeField] private Transform characterModel;
  [SerializeField] private Transform terrainHolder;
  //añadimos una variable para el texto de la puntuacion.
  [SerializeField] private TMPro.TextMeshProUGUI scoreText;

  [Header("Terrain objects")]
  [SerializeField] private Grass grassPrefab;
  //añadimos otra variable para la carretera, ya que es un obstaculo diferente a la hierba.
  [SerializeField] private Road roadPrefab;
  
  [Header("Game parameters")]
  [SerializeField] private float moveDuration = 0.2f;
  [SerializeField] private int spawnDistance = 20;

  enum GameState {
    Ready,
    Moving,
    Dead
  }
  private GameState gameState;
  private Vector2Int characterPos;
  private int spawnLocation;
  //guardamos tambien el objeto (obj) de cada fila de terreno, para poder destruirlo mas adelante cuando ya este lejos.
  private List<(float terrainHeight, HashSet<int> locations, GameObject obj)> obstacles = new();
// Variable para la puntuacion del jugador.
  private int score;

  void Awake() {
    //Inicia todo el estado inicial del juego.
    NewLevel();
  }

  private void NewLevel() {
    //para que el personaje pueda moverse.
    gameState = GameState.Ready;

    //reiniciamos la posicion del personaje.
    characterPos = new Vector2Int(0, -1);
    character.position = new Vector3(0, 0.2f, -1);
    character.GetComponent<Character>().Reset();
    
    //reiniciamos la puntuacion.
    score = 0;
    scoreText.text = "0";

    //eliminamos todo el terreno
    obstacles.Clear();
    foreach (Transform child in terrainHolder) {
      Destroy(child.gameObject);
    }

    //reiniciamos el nivel i regenramos todo
    spawnLocation = 0;
    for (int i = 0; i < spawnDistance; i++) {
      SpawnObstacle();
    }
  }

  private void SpawnObstacle() {
    
    // Aumentamos la probabilidad de que aparezca una carretera a medida que avanzamos en el juego.
    float roadProbability = Mathf.Lerp(0.5f, 0.9f, spawnLocation / 250f);

    if (Random.value < roadProbability) {
      // Creamos la carretera a la altura de 0.1f.
      Road road = Instantiate(roadPrefab, terrainHolder);
      //guardamos tambien el objeto de la carretera en la lista.
      obstacles.Add((0.1f, road.Init(spawnLocation), road.gameObject));
      //le ponemos nombre al objeto (posicion + tipo) para identificarlo facilmente en la jerarquia de Unity.
      road.gameObject.name = $"{spawnLocation} - Road";
    } else {
      // Crea suelo a la altura de 0.2f.
      Grass grass = Instantiate(grassPrefab, terrainHolder);
      //guardamos tambien el objeto de la hierba en la lista.
      obstacles.Add((0.2f, grass.Init(spawnLocation), grass.gameObject));
      //le ponemos nombre al objeto (posicion + tipo) para identificarlo facilmente en la jerarquia de Unity.
      grass.gameObject.name = $"{spawnLocation} - Grass";
    }
    // actualiza la nueva posicion de spawn.
    spawnLocation++;
  }

  private bool InStartArea(Vector2Int location) {
    // Posibilidad de poder moverse por toda el area de iniciar.
    if ((location.y > -5) && (location.y < 0) && (location.x > -6) && (location.x < 6)) {
      return true;
    }
    return false;
  }

  // Update se llama 1 vez por frame. Sirve para actualizar la posicion del personaje y el estado del juego.
  void Update() {
    //Solo vamos a cojer el input del jugador si el estado del juego es "Ready".
    if (gameState == GameState.Ready) {
      Vector2Int moveDirection = Vector2Int.zero;

      //if para evitar movimiento diagonal.
      if (Keyboard.current.upArrowKey.wasPressedThisFrame) {
        character.localRotation = Quaternion.identity;
        moveDirection.y = 1;
      } else if (Keyboard.current.downArrowKey.wasPressedThisFrame) {
        character.localRotation = Quaternion.Euler(0, 180, 0);
        moveDirection.y = -1;
      } else if (Keyboard.current.leftArrowKey.wasPressedThisFrame) {
        character.localRotation = Quaternion.Euler(0, -90, 0);
        moveDirection.x = -1;
      } else if (Keyboard.current.rightArrowKey.wasPressedThisFrame) {
        character.localRotation = Quaternion.Euler(0, 90, 0);
        moveDirection.x = 1;
      }

      // Si el jugador ha pulsado una tecla de movimiento, calculamos la nueva posición y la validamos.
      if (moveDirection != Vector2Int.zero) {
        Vector2Int destination = characterPos + moveDirection;
        // Permitimos moverse por el área de inicio, o por el terreno generado siempre que la casilla no tenga un obstáculo.
        if (InStartArea(destination) || ((destination.y >= 0) && !obstacles[destination.y].locations.Contains(destination.x))) {
          // Si la nueva posición es válida, actualizamos la posición del personaje.
          characterPos = destination;
          // Llamamos a la rutina para mover al objeto del personaje a la nueva posición.
          StartCoroutine(MoveCharacter());
          if ((destination.y + 1) > score) {
            score = destination.y + 1;
            scoreText.text = $"{score}";
          }
        }

        // Generamos nuevo terreno si hace falta, para que siempre haya terreno por delante del personaje.
        while (obstacles.Count < (characterPos.y + spawnDistance)) {
          SpawnObstacle();

          //Destruimos el terreno antiguo a medida que avanzamos, asi no mantenemos en memoria todo lo que ya hemos recorrido.
          //"oldIndex" es la fila que ha quedado a "spawnDistance" casillas por detras del personaje.
          int oldIndex = characterPos.y - spawnDistance;
          //solo la destruimos si existe (indice valido) y si no ha sido destruida ya.
          if ((oldIndex >= 0) && (obstacles[oldIndex].obj != null)) {
            Destroy(obstacles[oldIndex].obj);
          }
        }

        //Si el jugador retrocede demasiado (mas de 10 casillas por detras de su mejor puntuacion) termina la partida.
        //Esto evita que vuelva a zonas donde terreno ya esta destruido.
        if (characterPos.y < (score - 10)) {
          character.GetComponent<Character>().Kill(character.transform.position + new Vector3(0, 0.2f, 0.5f));
        }
      }
    }

    //Atajo temporal para reiniciar el juego si se muere
    if (gameState == GameState.Dead && Keyboard.current.spaceKey.wasPressedThisFrame) {
      NewLevel();
    }
    
    //Si estamos muertos, con Escape volvemos al menu.
    if (gameState == GameState.Dead && Keyboard.current.escapeKey.wasPressedThisFrame) {
      SceneManager.LoadScene(0);
    }

    // La camara sigue al personaje con un desplazamiento de (+2, 4, -3).
    Vector3 cameraPosition = new(character.position.x + 2, 4, character.position.z - 3);

    // Limitamos el movimiento de la camara en el eje x.
    // Solo sigue al personaje mientras esta entre -3 y +3.
    // Como el desplazamiento de la camara es +2, la posicion x de la camara va de -1 a +5.
    cameraPosition.x = Mathf.Clamp(cameraPosition.x, -1, 5);

    Camera.main.transform.position = cameraPosition;
  }

  private IEnumerator MoveCharacter() {
    gameState = GameState.Moving;
    float elapsedTime = 0f;

    //La altura "yHeight" cambia dependiendo si el personaje esta en la hierba o en la carretera.
    float yHeight = 0.2f;
    if (characterPos.y >= 0) {
      yHeight = obstacles[characterPos.y].terrainHeight;
    }


    Vector3 startPos = character.position;
    Vector3 endPos = new(characterPos.x, yHeight, characterPos.y);

    //Guardamos la rotacion inicial del modelo del personaje.
    Quaternion startRotation = characterModel.localRotation;

    while (elapsedTime < moveDuration) {
      //Calculamos el porcentaje de la animacion que se ha completado.
      float percent = elapsedTime / moveDuration;

      //actualizamos la posicion del personaje.
      Vector3 newPos = Vector3.Lerp(startPos, endPos, percent);

      //Hacemos que el personaje salte formando un arco durante el movimiento.
      newPos.y = yHeight + (0.5f * Mathf.Sin(Mathf.PI * percent));
      character.position = newPos;

      //Actualizamos la rotacion del modelo del personaje.
      Vector3 rotation = characterModel.localRotation.eulerAngles;
      characterModel.localRotation = Quaternion.Euler(-5f * Mathf.PI * Mathf.Cos(Mathf.PI * percent), rotation.y, rotation.z);

      //actualizamos el tiempo transcurrido "elapsedTime".
      elapsedTime += Time.deltaTime;

      yield return null;
    }

    // Aseguramos que el personaje llegue exactamente a la posición final.
    character.position = endPos;
    characterModel.localRotation = startRotation;

    //nos aseguramos de que el estado del juego siga siendo "Moving" al final.
    // si estamos muertos no queremos cambiar el estado a "Ready" ya que el juego ha terminado.
    if (gameState == GameState.Moving) {
      gameState = GameState.Ready;
    }
  }
  public void PlayerCollision() {
    //si ya estamos muertos no hacemos nada, asi la partida solo se registra una vez.
    if (gameState == GameState.Dead) return;

    // Cuando chocamos cambiamos el estado del juego a "Dead" para que no se pueda mover el personaje.
    gameState = GameState.Dead;

    //guardamos el resultado en el perfil. Como invitado no se guarda nada.
    Sessio.RegistrarPartida(score);
  }
    //estilo del texto de la interfaz (se crea una sola vez).
  private GUIStyle estilHud;

  //OnGUI dibuja una interfaz sencilla encima del juego: quien juega y la pantalla de muerte.
  void OnGUI() {
    if (estilHud == null) {
      estilHud = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold };
      estilHud.normal.textColor = Color.white;
    }
    estilHud.fontSize = Screen.height / 30;

    //abajo a la izquierda mostramos con que perfil se esta jugando.
    estilHud.alignment = TextAnchor.LowerLeft;
    string quien = Sessio.EsInvitat ? "Invitado (no se guarda el progreso)" : $"{Sessio.PerfilActiu.nom}  |  Record: {Sessio.PerfilActiu.record}";
    GUI.Label(new Rect(15, 0, Screen.width, Screen.height - 10), quien, estilHud);

    //pantalla de muerte: fondo oscuro con la puntuacion y las opciones.
    if (gameState == GameState.Dead) {
      GUI.color = new Color(0, 0, 0, 0.6f);
      GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
      GUI.color = Color.white;

      string text = $"HAS MUERTO\n\nPuntuacion: {Sessio.UltimaDistancia}";
      if (Sessio.NouRecord) text += "\nNUEVO RECORD!";
      text += "\n\nESPACIO: jugar de nuevo\nESC: volver al menu";
      if (!string.IsNullOrEmpty(Sessio.Missatge)) text += $"\n\nAVISO: {Sessio.Missatge}";

      estilHud.alignment = TextAnchor.MiddleCenter;
      GUI.Label(new Rect(0, 0, Screen.width, Screen.height), text, estilHud);
    }
  }
}
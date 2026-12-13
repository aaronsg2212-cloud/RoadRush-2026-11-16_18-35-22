/*
 * Perfil.cs
 *
 * Clases de datos del jugador. No tienen logica de juego, solo representan la informacion que se guarda en el JSON.
 */

//List
using System.Collections.Generic;

//Serializable: permite que Unity (JsonUtility) pueda convertir esta clase a JSON y reconstruirla despues.
[System.Serializable]
public class Perfil {
  public string idPerfil;
  public string nom;
  public int record;
  public int monedes;
  public int partidesJugades;
  public int distanciaTotal;
}

//JsonUtility no puede serializar una lista suelta, por eso la envolvemos en una clase.
[System.Serializable]
public class PerfilsData {
  public List<Perfil> perfils = new();
}

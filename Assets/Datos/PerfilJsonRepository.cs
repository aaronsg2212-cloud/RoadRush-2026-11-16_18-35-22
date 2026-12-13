/*
 * PerfilJsonRepository.cs
 *
 * Se encarga de guardar y cargar los perfiles en un fichero JSON.
 * La interfaz IPerfilRepository permitira cambiar a MariaDB mas adelante sin tocar el resto del juego.
 */

//File, Directory, Path
using System;
using System.IO;
//List
using System.Collections.Generic;
using UnityEngine;

public interface IPerfilRepository {
  List<Perfil> Carregar();
  bool Desar(List<Perfil> perfils);
  //ultimo error producido al leer o escribir (null si todo ha ido bien). La interfaz lo puede mostrar al jugador.
  string UltimError { get; }
}

public class PerfilJsonRepository : IPerfilRepository {
  //carpeta y fichero donde se guardan los datos. persistentDataPath es una ruta que Unity garantiza que se puede escribir.
  private readonly string carpeta = Path.Combine(Application.persistentDataPath, "RoadRush");
  private readonly string fitxer;

  public string UltimError { get; private set; }
  public string RutaFitxer => fitxer;

  public PerfilJsonRepository() {
    fitxer = Path.Combine(carpeta, "perfils.json");
  }

  public List<Perfil> Carregar() {
    UltimError = null;

    //si el fichero no existe (primera vez que se juega) no es un error: empezamos con una lista vacia.
    if (!File.Exists(fitxer)) {
      return new List<Perfil>();
    }

    try {
      string json = File.ReadAllText(fitxer);
      PerfilsData data = JsonUtility.FromJson<PerfilsData>(json);

      //si el JSON esta vacio o no se puede interpretar, FromJson puede devolver null.
      if (data == null || data.perfils == null) {
        throw new FormatException("El fichero no contiene datos validos.");
      }
      return data.perfils;
    } catch (Exception e) {
      //el fichero existe pero esta corrupto o no se puede leer: lo guardamos como copia para no perderlo y empezamos de cero.
      UltimError = $"No se han podido leer los perfiles: {e.Message}";
      Debug.LogWarning(UltimError);
      GuardarCopiaCorrupta();
      return new List<Perfil>();
    }
  }

  public bool Desar(List<Perfil> perfils) {
    UltimError = null;

    try {
      //si la carpeta no existe la creamos (no da error si ya existe).
      Directory.CreateDirectory(carpeta);

      PerfilsData data = new() { perfils = perfils };
      string json = JsonUtility.ToJson(data, true);

      //escribimos primero en un fichero temporal y despues lo movemos, asi si falla a medias no perdemos el fichero bueno.
      string temporal = fitxer + ".tmp";
      File.WriteAllText(temporal, json);
      if (File.Exists(fitxer)) {
        File.Delete(fitxer);
      }
      File.Move(temporal, fitxer);
      return true;
    } catch (Exception e) {
      UltimError = $"No se han podido guardar los perfiles: {e.Message}";
      Debug.LogWarning(UltimError);
      return false;
    }
  }

  private void GuardarCopiaCorrupta() {
    try {
      string copia = fitxer + ".corrupte";
      if (File.Exists(copia)) {
        File.Delete(copia);
      }
      File.Move(fitxer, copia);
    } catch (Exception e) {
      Debug.LogWarning($"No se ha podido apartar el fichero corrupto: {e.Message}");
    }
  }
}

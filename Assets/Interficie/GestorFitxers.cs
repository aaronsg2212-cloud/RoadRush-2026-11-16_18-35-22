/*
 * GestorFitxers.cs
 *
 * Operaciones basicas con ficheros y carpetas (crear, copiar, mover y eliminar) que usa el resto del juego.
 * Cada metodo devuelve null si todo ha ido bien, o un mensaje de error si algo ha fallado.
 */

using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static class GestorFitxers {
  //carpeta donde se guarda todo lo del juego. persistentDataPath es una ruta que Unity garantiza que se puede escribir.
  public static string Base => Path.Combine(Application.persistentDataPath, "RoadRush");

  //COPIAR: crea una copia del fichero con la fecha en el nombre y borra las copias mas antiguas (se queda con "maxCopies").
  public static string CopiarAmbData(string origen, string carpetaDesti, int maxCopies) {
    try {
      //si no hay nada que copiar (primera vez que se juega) no es un error.
      if (!File.Exists(origen)) {
        return null;
      }

      //crea la carpeta si no existe (no da error si ya existe).
      Directory.CreateDirectory(carpetaDesti);

      string nom = Path.GetFileNameWithoutExtension(origen);
      string ext = Path.GetExtension(origen);
      string desti = Path.Combine(carpetaDesti, $"{nom}_{DateTime.Now:yyyyMMdd_HHmmss}{ext}");
      File.Copy(origen, desti, true);

      //ELIMINAR: borramos las copias antiguas. El nombre lleva la fecha, asi que ordenar por nombre es ordenar por fecha.
      FileInfo[] copies = new DirectoryInfo(carpetaDesti)
        .GetFiles($"{nom}_*{ext}")
        .OrderByDescending(f => f.Name)
        .ToArray();
      for (int i = maxCopies; i < copies.Length; i++) {
        File.Delete(copies[i].FullName);
      }
      return null;
    } catch (Exception e) {
      return $"No se ha podido crear la copia de seguridad: {e.Message}";
    }
  }

  //MOVER: mueve el fichero a otra carpeta anadiendole la fecha al nombre para no pisar ficheros anteriores.
  public static string Moure(string origen, string carpetaDesti) {
    try {
      Directory.CreateDirectory(carpetaDesti);

      string nom = Path.GetFileNameWithoutExtension(origen);
      string ext = Path.GetExtension(origen);
      string desti = Path.Combine(carpetaDesti, $"{nom}_{DateTime.Now:yyyyMMdd_HHmmss}{ext}");
      File.Move(origen, desti);
      return null;
    } catch (Exception e) {
      return $"No se ha podido mover el fichero: {e.Message}";
    }
  }
}

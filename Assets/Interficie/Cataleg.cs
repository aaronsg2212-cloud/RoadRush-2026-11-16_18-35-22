/*
 * Cataleg.cs
 *
 * Catalogo de personajes y conversion de formatos: se importa un CSV y se convierte a JSON para que el juego lo use.
 * Esta separado de la logica del juego, como pedia la propuesta.
 */

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class Personatge {
  public int id;
  public string nom;
  public int cost;
}

//JsonUtility no puede serializar una lista suelta, por eso la envolvemos en una clase.
[Serializable]
public class CatalegData {
  public List<Personatge> personatges = new();
}

public static class CatalegConversor {
  //carpeta donde el usuario deja el CSV a importar, y carpeta donde se mueve despues de importarlo.
  public static string CarpetaImportar => Path.Combine(GestorFitxers.Base, "Importar");
  public static string CarpetaImportats => Path.Combine(GestorFitxers.Base, "Importats");
  public static string RutaCsv => Path.Combine(CarpetaImportar, "catalogo_personajes.csv");
  public static string RutaJson => Path.Combine(GestorFitxers.Base, "catalogo_personajes.json");

  //Crea un CSV de ejemplo para poder probar la importacion. No sobreescribe uno existente.
  public static string CrearCsvDeExemple() {
    try {
      if (File.Exists(RutaCsv)) {
        return "Ya hay un CSV pendiente de importar.";
      }
      Directory.CreateDirectory(CarpetaImportar);
      File.WriteAllText(RutaCsv, "id,nombre,coste\n1,Polloito,0\n2,Gallo,50\n3,Gato,200\n");
      return $"CSV de ejemplo creado en:\n{RutaCsv}";
    } catch (Exception e) {
      return $"No se ha podido crear el CSV de ejemplo: {e.Message}";
    }
  }

  //Convierte el CSV a JSON. Devuelve un mensaje con el resultado para mostrarlo en pantalla.
  public static string Importar() {
    if (!File.Exists(RutaCsv)) {
      return $"No hay ningun CSV para importar en:\n{RutaCsv}";
    }

    string[] linies;
    try {
      linies = File.ReadAllLines(RutaCsv);
    } catch (Exception e) {
      return $"No se ha podido leer el CSV: {e.Message}";
    }

    //la primera linea es la cabecera, asi que necesitamos al menos 2 lineas.
    if (linies.Length < 2) {
      return "El CSV esta vacio o solo tiene la cabecera.";
    }

    //Excel en espanol guarda los CSV con ";" y otros programas con ",". Lo detectamos en la cabecera.
    char separador = linies[0].Contains(';') ? ';' : ',';

    CatalegData data = new();
    int errors = 0;

    for (int i = 1; i < linies.Length; i++) {
      if (string.IsNullOrWhiteSpace(linies[i])) {
        continue;
      }

      //cada linea tiene que tener 3 columnas (id, nombre, coste) y id y coste deben ser numeros validos.
      string[] c = linies[i].Split(separador);
      int id = 0;
      int cost = 0;
      bool valida = c.Length == 3
        && int.TryParse(c[0].Trim(), out id)
        && int.TryParse(c[2].Trim(), out cost)
        && cost >= 0
        && !string.IsNullOrWhiteSpace(c[1]);

      if (!valida) {
        //una linea incorrecta no rompe la importacion: se ignora y se avisa.
        errors++;
        Debug.LogWarning($"CSV: la linea {i + 1} no es valida y se ignora: {linies[i]}");
        continue;
      }
      data.personatges.Add(new Personatge { id = id, nom = c[1].Trim(), cost = cost });
    }

    //si no hay ninguna linea valida no tocamos el JSON que ya hubiera.
    if (data.personatges.Count == 0) {
      return $"No se ha importado nada: ninguna linea valida ({errors} con errores).";
    }

    try {
      Directory.CreateDirectory(GestorFitxers.Base);
      File.WriteAllText(RutaJson, JsonUtility.ToJson(data, true));
    } catch (Exception e) {
      return $"No se ha podido guardar el JSON: {e.Message}";
    }

    //una vez convertido, movemos el CSV a la carpeta de importados para no importarlo dos veces.
    string errorMoure = GestorFitxers.Moure(RutaCsv, CarpetaImportats);
    string resum = $"Importados {data.personatges.Count} personajes ({errors} lineas con errores).";
    return errorMoure == null ? resum : resum + "\n" + errorMoure;
  }

  //Lee el catalogo ya convertido (el JSON). Si no existe o esta mal, devuelve una lista vacia.
  public static List<Personatge> Carregar() {
    try {
      if (!File.Exists(RutaJson)) {
        return new List<Personatge>();
      }
      CatalegData data = JsonUtility.FromJson<CatalegData>(File.ReadAllText(RutaJson));
      return data?.personatges ?? new List<Personatge>();
    } catch (Exception e) {
      Debug.LogWarning($"No se ha podido leer el catalogo: {e.Message}");
      return new List<Personatge>();
    }
  }
}

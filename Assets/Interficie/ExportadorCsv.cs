/*
 * ExportadorCsv.cs
 *
 * Conversion de formatos: los perfiles se guardan en JSON y aqui se exportan a un CSV (usuarios con sus records y estadisticas).
 * Esta separado de la logica del juego.
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

public static class ExportadorCsv {
  //Excel en espanol abre bien los CSV separados por ";". Si se quiere otro separador basta con cambiarlo aqui.
  private const string Separador = ";";

  public static string Carpeta => Path.Combine(GestorFitxers.Base, "Exportats");
  public static string RutaCsv => Path.Combine(Carpeta, "perfils.csv");

  //Exporta los perfiles a CSV. Devuelve un mensaje con el resultado para mostrarlo en pantalla.
  public static string Exportar(List<Perfil> perfils) {
    try {
      if (perfils == null || perfils.Count == 0) {
        return "No hay perfiles que exportar.";
      }

      //crea la carpeta si no existe (no da error si ya existe).
      Directory.CreateDirectory(Carpeta);

      //si ya habia una exportacion anterior, la movemos a la carpeta "Antics" para no perderla.
      if (File.Exists(RutaCsv)) {
        string errorMoure = GestorFitxers.Moure(RutaCsv, Path.Combine(Carpeta, "Antics"));
        if (errorMoure != null) {
          return errorMoure;
        }
      }

      //primera linea: cabecera. Despues una linea por perfil, ordenados de mayor a menor record.
      StringBuilder sb = new();
      sb.AppendLine(string.Join(Separador, "id", "nombre", "record", "partidas_jugadas", "distancia_total", "monedas"));
      foreach (Perfil p in perfils.OrderByDescending(x => x.record)) {
        sb.AppendLine(string.Join(Separador, p.idPerfil, Escapar(p.nom), p.record, p.partidesJugades, p.distanciaTotal, p.monedes));
      }

      //UTF8 con BOM para que Excel muestre bien las tildes y las enes.
      File.WriteAllText(RutaCsv, sb.ToString(), new UTF8Encoding(true));
      return $"Exportados {perfils.Count} perfiles a:\n{RutaCsv}";
    } catch (Exception e) {
      //por ejemplo, si el CSV esta abierto en Excel o no hay permisos de escritura.
      return $"No se ha podido exportar: {e.Message}";
    }
  }

  //Si el nombre tiene ; , comillas o saltos de linea, se pone entre comillas para no romper las columnas del CSV.
  private static string Escapar(string text) {
    if (string.IsNullOrEmpty(text)) {
      return "";
    }
    if (text.IndexOfAny(new[] { ';', ',', '"', '\n', '\r' }) >= 0) {
      return "\"" + text.Replace("\"", "\"\"") + "\"";
    }
    return text;
  }
}

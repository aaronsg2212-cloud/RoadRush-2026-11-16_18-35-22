/*
 * Sessio.cs
 *
 * Guarda quien esta jugando (perfil activo o invitado) y la lista de perfiles.
 * Es una clase estatica, asi que los datos se mantienen al cambiar de escena (menu <-> juego).
 */

using System;
using System.Collections.Generic;
using System.IO;

public static class Sessio {
  private static PerfilJsonRepository repo;
  private static List<Perfil> perfils;
  private static bool copiaFeta;

  //perfil con la sesion iniciada. Si es null estamos jugando como invitado.
  public static Perfil PerfilActiu { get; private set; }
  public static bool EsInvitat => PerfilActiu == null;
  public static List<Perfil> Perfils => perfils;

  //mensaje de aviso o error para mostrar en pantalla (null si no hay nada que avisar).
  public static string Missatge { get; set; }

  //datos de la ultima partida, para la pantalla de muerte.
  public static int UltimaDistancia { get; private set; }
  public static bool NouRecord { get; private set; }

  //Carga los perfiles una sola vez al abrir el juego.
  public static void Inicialitzar() {
    if (perfils != null) {
      return;
    }

    repo = new PerfilJsonRepository();
    perfils = repo.Carregar();
    Missatge = repo.UltimError;

    //copia de seguridad de los perfiles, una vez por cada vez que se abre el juego (se guardan las 5 ultimas).
    if (!copiaFeta) {
      string errorCopia = GestorFitxers.CopiarAmbData(repo.RutaFitxer, Path.Combine(GestorFitxers.Base, "Backups"), 5);
      if (errorCopia != null) {
        Missatge = errorCopia;
      }
      copiaFeta = true;
    }
  }

  public static bool CrearPerfil(string nom) {
    Missatge = null;
    nom = (nom ?? "").Trim();

    if (nom.Length < 2) {
      Missatge = "El nombre debe tener al menos 2 caracteres.";
      return false;
    }
    if (perfils.Exists(p => string.Equals(p.nom, nom, StringComparison.OrdinalIgnoreCase))) {
      Missatge = "Ya existe un perfil con ese nombre.";
      return false;
    }

    Perfil nou = new() {
      idPerfil = Guid.NewGuid().ToString("N").Substring(0, 8),
      nom = nom
    };
    perfils.Add(nou);
    PerfilActiu = nou;
    Desar();
    return true;
  }

  public static void IniciarSessio(Perfil perfil) {
    Missatge = null;
    PerfilActiu = perfil;
  }

  public static void TancarSessio() {
    Missatge = null;
    PerfilActiu = null;
  }

  public static void EliminarPerfilActiu() {
    Missatge = null;
    if (PerfilActiu == null) {
      return;
    }
    perfils.Remove(PerfilActiu);
    PerfilActiu = null;
    Desar();
  }

  //Se llama al morir. Como invitado no se guarda nada; con sesion iniciada se actualizan las estadisticas y se guarda.
  public static void RegistrarPartida(int distancia) {
    Missatge = null;
    UltimaDistancia = distancia;
    NouRecord = false;

    if (EsInvitat) {
      return;
    }

    PerfilActiu.partidesJugades++;
    PerfilActiu.distanciaTotal += distancia;
    if (distancia > PerfilActiu.record) {
      PerfilActiu.record = distancia;
      NouRecord = true;
    }
    Desar();
  }

  private static void Desar() {
    //si falla al escribir, el juego sigue funcionando y se avisa al jugador.
    if (!repo.Desar(perfils)) {
      Missatge = repo.UltimError;
    }
  }
}
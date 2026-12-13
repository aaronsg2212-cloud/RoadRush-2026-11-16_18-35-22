/*
 * MenuPrincipal.cs
 *
 * Menu del juego dibujado por codigo con OnGUI
 * Pantallas: principal, iniciar sesion / crear perfil, estadisticas, clasificacion (con exportacion a CSV) y personajes.
 */

using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour {
  private enum Pantalla { Principal, Login, Estadistiques, Classificacio, Personatges }
  private Pantalla pantalla = Pantalla.Principal;

  //indice de la escena del juego en Build Settings (el menu es la 0 y el juego la 1).
  private const int EscenaJoc = 1;

  private string nouNom = "";
  private Vector2 scroll;
  private bool confirmarEliminar;
  private string missatgeExport = "";
  private bool exportFet;

  private GUIStyle estilTitol, estilSubtitol, estilText, estilPetit, estilAvis, estilBoto, estilCamp;
  private Texture2D texFons, texPanell, texBoto, texBotoHover, texCamp;

  void Start() {
    //carga los perfiles (solo la primera vez).
    Sessio.Inicialitzar();
  }

  void OnGUI() {
    CrearEstils();

    //escalamos la interfaz para que se vea igual en cualquier resolucion (esta pensada para 1280x720).
    float escala = Screen.height / 720f;
    GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(escala, escala, 1f));
    float ample = Screen.width / escala;

    //fondo y panel central.
    GUI.DrawTexture(new Rect(0, 0, ample, 720), texFons);
    Rect panell = new((ample - 460f) / 2f, 20f, 460f, 680f);
    GUI.DrawTexture(panell, texPanell);

    GUILayout.BeginArea(new Rect(panell.x + 30, panell.y + 20, panell.width - 60, panell.height - 40));
    switch (pantalla) {
      case Pantalla.Principal: Principal(); break;
      case Pantalla.Login: Login(); break;
      case Pantalla.Estadistiques: Estadistiques(); break;
      case Pantalla.Classificacio: Classificacio(); break;
      case Pantalla.Personatges: Personatges(); break;
    }

    //avisos y errores (por ejemplo si no se ha podido leer o guardar un fichero).
    if (!string.IsNullOrEmpty(Sessio.Missatge)) {
      GUILayout.Space(8);
      GUILayout.Label(Sessio.Missatge, estilAvis);
    }
    GUILayout.EndArea();
  }

  private void Principal() {
    GUILayout.Label("ROADRUSH", estilTitol);

    if (!Sessio.EsInvitat) {
      GUILayout.Label($"Hola, {Sessio.PerfilActiu.nom}", estilSubtitol);
      GUILayout.Space(10);
      if (Boto("JUGAR")) Jugar();
      if (Boto("ESTADISTICAS")) { confirmarEliminar = false; pantalla = Pantalla.Estadistiques; }
      if (Boto("CLASIFICACION")) pantalla = Pantalla.Classificacio;
      if (Boto("PERSONAJES")) pantalla = Pantalla.Personatges;
      if (Boto("CERRAR SESION")) Sessio.TancarSessio();
    } else {
      GUILayout.Label("Sin sesion iniciada", estilSubtitol);
      GUILayout.Space(10);
      if (Boto("INICIAR SESION")) pantalla = Pantalla.Login;
      if (Boto("JUGAR COMO INVITADO")) Jugar();
      GUILayout.Label("Como invitado no se guarda tu progreso", estilPetit);
      if (Boto("CLASIFICACION")) pantalla = Pantalla.Classificacio;
      if (Boto("PERSONAJES")) pantalla = Pantalla.Personatges;
    }

    if (Boto("SALIR")) Sortir();
  }

  private void Login() {
    GUILayout.Label("INICIAR SESION", estilSubtitol);
    GUILayout.Label("Elige un perfil", estilText);

    scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(190));
    if (Sessio.Perfils.Count == 0) {
      GUILayout.Label("Todavia no hay perfiles.", estilPetit);
    }
    foreach (Perfil p in Sessio.Perfils) {
      if (Boto($"{p.nom}   (record {p.record})")) {
        Sessio.IniciarSessio(p);
        pantalla = Pantalla.Principal;
      }
    }
    GUILayout.EndScrollView();

    GUILayout.Label("o crea uno nuevo", estilText);
    nouNom = GUILayout.TextField(nouNom, 16, estilCamp);
    if (Boto("CREAR PERFIL")) {
      if (Sessio.CrearPerfil(nouNom)) {
        nouNom = "";
        pantalla = Pantalla.Principal;
      }
    }
    if (Boto("VOLVER")) { Sessio.Missatge = null; pantalla = Pantalla.Principal; }
  }

  private void Estadistiques() {
    Perfil p = Sessio.PerfilActiu;
    if (p == null) {
      pantalla = Pantalla.Principal;
      return;
    }

    GUILayout.Label("ESTADISTICAS", estilSubtitol);
    GUILayout.Space(10);
    Fila("Perfil", p.nom);
    Fila("Record", p.record.ToString());
    Fila("Partidas jugadas", p.partidesJugades.ToString());
    Fila("Distancia total", p.distanciaTotal.ToString());
    Fila("Monedas", p.monedes.ToString());
    GUILayout.Space(20);

    //para evitar borrados accidentales hay que pulsar dos veces.
    if (Boto(confirmarEliminar ? "SEGURO? PULSA DE NUEVO" : "ELIMINAR PERFIL")) {
      if (confirmarEliminar) {
        Sessio.EliminarPerfilActiu();
        confirmarEliminar = false;
        pantalla = Pantalla.Principal;
      } else {
        confirmarEliminar = true;
      }
    }
    if (Boto("VOLVER")) pantalla = Pantalla.Principal;
  }

  //Lista de todos los perfiles con su record (de mayor a menor) y boton para exportarla a CSV.
  private void Classificacio() {
    GUILayout.Label("CLASIFICACION", estilSubtitol);

    List<Perfil> ordenats = Sessio.Perfils.OrderByDescending(x => x.record).ToList();
    scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(220));
    if (ordenats.Count == 0) {
      GUILayout.Label("Todavia no hay perfiles.", estilPetit);
    }
    for (int i = 0; i < ordenats.Count; i++) {
      Fila($"{i + 1}. {ordenats[i].nom}", ordenats[i].record.ToString());
    }
    GUILayout.EndScrollView();

    if (Boto("EXPORTAR A CSV")) {
      missatgeExport = ExportadorCsv.Exportar(Sessio.Perfils);
      exportFet = File.Exists(ExportadorCsv.RutaCsv);
    }
    //una vez exportado, permitimos abrir la carpeta donde ha quedado el fichero.
    if (exportFet && Boto("ABRIR CARPETA")) {
      Application.OpenURL("file://" + ExportadorCsv.Carpeta);
    }
    if (!string.IsNullOrEmpty(missatgeExport)) {
      GUILayout.Label(missatgeExport, estilPetit);
    }
    if (Boto("VOLVER")) pantalla = Pantalla.Principal;
  }

  //Apartado pendiente
  private void Personatges() {
    GUILayout.Label("PERSONAJES", estilSubtitol);
    GUILayout.Space(30);
    GUILayout.Label("PROXIMAMENTE", estilSubtitol);
    GUILayout.Space(10);
    GUILayout.Label("Aqui podras desbloquear nuevos personajes con las monedas que consigas.", estilPetit);
    GUILayout.Space(30);
    if (Boto("VOLVER")) pantalla = Pantalla.Principal;
  }

  private void Jugar() {
    SceneManager.LoadScene(EscenaJoc);
  }

  private void Sortir() {
#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
  }

  private bool Boto(string text) {
    return GUILayout.Button(text, estilBoto);
  }

  private void Fila(string etiqueta, string valor) {
    GUILayout.BeginHorizontal();
    GUILayout.Label(etiqueta, estilText);
    GUILayout.FlexibleSpace();
    GUILayout.Label(valor, estilText);
    GUILayout.EndHorizontal();
  }

  //---- Estilos (colores y fuentes). Se crean una sola vez. ----

  private static Texture2D Tex(Color c) {
    Texture2D t = new(1, 1);
    t.SetPixel(0, 0, c);
    t.Apply();
    return t;
  }

  private static void ColorText(GUIStyle s, Color c) {
    s.normal.textColor = s.hover.textColor = s.active.textColor = s.focused.textColor = c;
  }

  private void CrearEstils() {
    if (estilBoto != null) return;

    Color fosc = new(0.12f, 0.15f, 0.24f);
    Color arena = new(0.96f, 0.72f, 0.30f);
    Color clar = new(0.90f, 0.92f, 0.97f);

    texFons = Tex(fosc);
    texPanell = Tex(new Color(0.17f, 0.21f, 0.33f));
    texBoto = Tex(arena);
    texBotoHover = Tex(new Color(1f, 0.85f, 0.45f));
    texCamp = Tex(new Color(0.09f, 0.11f, 0.18f));

    estilTitol = new GUIStyle(GUI.skin.label) { fontSize = 56, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
    ColorText(estilTitol, arena);

    estilSubtitol = new GUIStyle(GUI.skin.label) { fontSize = 28, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
    ColorText(estilSubtitol, clar);

    estilText = new GUIStyle(GUI.skin.label) { fontSize = 22, alignment = TextAnchor.MiddleLeft };
    ColorText(estilText, clar);

    estilPetit = new GUIStyle(GUI.skin.label) { fontSize = 16, alignment = TextAnchor.MiddleCenter, wordWrap = true };
    ColorText(estilPetit, new Color(0.70f, 0.75f, 0.85f));

    estilAvis = new GUIStyle(GUI.skin.label) { fontSize = 17, alignment = TextAnchor.MiddleCenter, wordWrap = true };
    ColorText(estilAvis, new Color(1f, 0.80f, 0.30f));

    estilBoto = new GUIStyle(GUI.skin.button) { fontSize = 22, fontStyle = FontStyle.Bold, fixedHeight = 52, alignment = TextAnchor.MiddleCenter };
    estilBoto.border = new RectOffset(0, 0, 0, 0);
    estilBoto.margin = new RectOffset(0, 0, 6, 6);
    estilBoto.normal.background = texBoto;
    estilBoto.hover.background = estilBoto.active.background = texBotoHover;
    ColorText(estilBoto, fosc);

    estilCamp = new GUIStyle(GUI.skin.textField) { fontSize = 22, fixedHeight = 46, alignment = TextAnchor.MiddleCenter };
    estilCamp.border = new RectOffset(0, 0, 0, 0);
    estilCamp.margin = new RectOffset(0, 0, 6, 6);
    estilCamp.normal.background = estilCamp.hover.background = estilCamp.active.background = estilCamp.focused.background = texCamp;
    ColorText(estilCamp, Color.white);
  }
}
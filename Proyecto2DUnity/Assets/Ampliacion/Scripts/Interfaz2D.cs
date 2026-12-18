using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Elementos de interfaz reutilizados por el HUD y las pantallas.
public static class Interfaz2D
{
    public static readonly Color Fondo = new Color(0.08f, 0.035f, 0.16f);
    public static readonly Color FondoPanel = new Color(0.17f, 0.08f, 0.28f, 0.94f);
    public static readonly Color Rosa = new Color(0.95f, 0.16f, 0.55f);
    public static readonly Color Cian = new Color(0.25f, 0.94f, 0.91f);
    public static readonly Color Dorado = new Color(1f, 0.72f, 0.29f);
    private static Font fuente;

    public static Canvas CrearCanvas(string nombre)
    {
        if (EventSystem.current == null)
        {
            GameObject eventos = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            eventos.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }
        GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = objeto.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler escala = objeto.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1600, 900);
        escala.matchWidthOrHeight = 0.5f;
        return canvas;
    }

    private static RectTransform Rectangulo(Transform padre, string nombre, Vector2 posicion, Vector2 tamano)
    {
        GameObject objeto = new GameObject(nombre, typeof(RectTransform));
        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.SetParent(padre, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamano;
        return rect;
    }

    public static Image Panel(Transform padre, Vector2 posicion, Vector2 tamano, Color color)
    {
        RectTransform rect = Rectangulo(padre, "Panel", posicion, tamano);
        Image imagen = rect.gameObject.AddComponent<Image>();
        imagen.color = color;
        imagen.raycastTarget = false;
        return imagen;
    }

    public static Text Texto(Transform padre, string contenido, Vector2 posicion, Vector2 tamano, int letra, Color color)
    {
        RectTransform rect = Rectangulo(padre, "Texto", posicion, tamano);
        Text texto = rect.gameObject.AddComponent<Text>();
        if (fuente == null) fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.font = fuente;
        texto.fontSize = letra;
        texto.color = color;
        texto.alignment = TextAnchor.MiddleCenter;
        texto.horizontalOverflow = HorizontalWrapMode.Wrap;
        texto.verticalOverflow = VerticalWrapMode.Overflow;
        texto.raycastTarget = false;
        texto.text = contenido;
        return texto;
    }

    public static Button Boton(Transform padre, string titulo, Vector2 posicion, Vector2 tamano, Action accion, bool habilitado = true)
    {
        RectTransform rect = Rectangulo(padre, titulo, posicion, tamano);
        Image imagen = rect.gameObject.AddComponent<Image>();
        imagen.color = habilitado ? Rosa : new Color(0.25f, 0.20f, 0.34f);
        Button boton = rect.gameObject.AddComponent<Button>();
        Outline borde = rect.gameObject.AddComponent<Outline>();
        borde.effectColor = new Color(0.35f, 0.95f, 0.92f, 0.7f);
        borde.effectDistance = new Vector2(2, -2);
        boton.targetGraphic = imagen;
        boton.interactable = habilitado;
        ColorBlock colores = boton.colors;
        colores.highlightedColor = new Color(0.7f, 1f, 0.95f);
        colores.pressedColor = new Color(0.65f, 0.65f, 0.85f);
        boton.colors = colores;
        if (accion != null) boton.onClick.AddListener(() => accion());
        Texto(rect, titulo, Vector2.zero, tamano - new Vector2(12, 4), 25, Color.white);
        return boton;
    }

    public static void Decoracion(Transform padre, Sprite fondo)
    {
        Panel(padre, Vector2.zero, new Vector2(4000, 2500), Fondo);
        if (fondo != null)
        {
            Image paisaje = Panel(padre, Vector2.zero, new Vector2(1800, 1050), new Color(0.65f, 0.52f, 0.8f, 0.8f));
            paisaje.sprite = fondo;
            paisaje.preserveAspect = false;
        }
        Panel(padre, new Vector2(0, 300), new Vector2(1600, 3), Rosa);
        Panel(padre, new Vector2(0, -300), new Vector2(1600, 3), Cian);
        for (int i = 0; i < 13; i++)
        {
            Image cristal = Panel(padre, new Vector2(-720 + i * 120, i % 2 == 0 ? 410 : -410), new Vector2(16, 16), i % 2 == 0 ? Rosa : Cian);
            cristal.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
        }
    }
}

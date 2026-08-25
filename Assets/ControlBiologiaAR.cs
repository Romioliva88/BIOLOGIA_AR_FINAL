using UnityEngine;
using TMPro;

public class ControlBiologiaAR : MonoBehaviour
{
    [Header("Imagenes")]
    public GameObject celulaAnimal;
    public GameObject celulaVegetal;
    public GameObject nucleo;
    public GameObject mitocondria;

    [Header("Texto")]
    public TextMeshProUGUI textoInfo;

    [Header("Gestos")]
    public float escalaMinima = 0.05f;
    public float escalaMaxima = 3f;

    private GameObject[] imagenes;
    private int indiceActual = 0;

    private Vector2 inicioDeslizamiento;
    private bool arrastrando = false;

    private float distanciaInicial;
    private Vector3 escalaInicial;

    private float anguloInicial;
    private float rotacionInicialZ;

    void Start()
    {
        imagenes = new GameObject[]
        {
            celulaAnimal,
            celulaVegetal,
            nucleo,
            mitocondria
        };

        MostrarImagen(0);

        if (textoInfo != null)
        {
            textoInfo.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        // DOS DEDOS: ZOOM + ROTACION
        if (Input.touchCount == 2)
        {
            Touch t1 = Input.GetTouch(0);
            Touch t2 = Input.GetTouch(1);

            float distanciaActual = Vector2.Distance(t1.position, t2.position);

            float anguloActual = Mathf.Atan2(
                t2.position.y - t1.position.y,
                t2.position.x - t1.position.x
            ) * Mathf.Rad2Deg;

            if (t1.phase == TouchPhase.Began || t2.phase == TouchPhase.Began)
            {
                distanciaInicial = distanciaActual;
                escalaInicial = ImagenActual().transform.localScale;

                anguloInicial = anguloActual;
                rotacionInicialZ = ImagenActual().transform.localEulerAngles.z;
            }
            else
            {
                if (distanciaInicial > 0)
                {
                    float factor = distanciaActual / distanciaInicial;
                    Vector3 nuevaEscala = escalaInicial * factor;

                    float escala = Mathf.Clamp(
                        nuevaEscala.x,
                        escalaMinima,
                        escalaMaxima
                    );

                    ImagenActual().transform.localScale =
                        new Vector3(escala, escala, escala);
                }

                float diferencia = anguloActual - anguloInicial;

                Vector3 rotacion = ImagenActual().transform.localEulerAngles;
                rotacion.z = rotacionInicialZ + diferencia;

                ImagenActual().transform.localEulerAngles = rotacion;
            }

            return;
        }

        // UN DEDO
        if (Input.touchCount == 1)
        {
            Touch toque = Input.GetTouch(0);

            if (toque.phase == TouchPhase.Began)
            {
                inicioDeslizamiento = toque.position;
                arrastrando = true;
            }

            if (toque.phase == TouchPhase.Ended && arrastrando)
            {
                Vector2 diferencia = toque.position - inicioDeslizamiento;

                // DESLIZAR DERECHA / IZQUIERDA
                if (Mathf.Abs(diferencia.x) > 120)
                {
                    if (diferencia.x < 0)
                    {
                        SiguienteImagen();
                    }
                    else
                    {
                        ImagenAnterior();
                    }
                }
                else
                {
                    // TOQUE SIMPLE = TEXTO
                    MostrarOcultarTexto();
                }

                arrastrando = false;
            }
        }
    }

    GameObject ImagenActual()
    {
        return imagenes[indiceActual];
    }

    void MostrarImagen(int indice)
    {
        indiceActual = indice;

        for (int i = 0; i < imagenes.Length; i++)
        {
            if (imagenes[i] != null)
            {
                imagenes[i].SetActive(i == indiceActual);
            }
        }

        ActualizarTexto();

        if (textoInfo != null)
        {
            textoInfo.gameObject.SetActive(false);
        }
    }

    void SiguienteImagen()
    {
        indiceActual++;

        if (indiceActual >= imagenes.Length)
        {
            indiceActual = 0;
        }

        MostrarImagen(indiceActual);
    }

    void ImagenAnterior()
    {
        indiceActual--;

        if (indiceActual < 0)
        {
            indiceActual = imagenes.Length - 1;
        }

        MostrarImagen(indiceActual);
    }

    void MostrarOcultarTexto()
    {
        if (textoInfo == null)
            return;

        textoInfo.gameObject.SetActive(
            !textoInfo.gameObject.activeSelf
        );
    }

    void ActualizarTexto()
    {
        if (textoInfo == null)
            return;

        switch (indiceActual)
        {
            case 0:
                textoInfo.text =
                    "CELULA ANIMAL\n" +
                    "Es la unidad basica de los animales. " +
                    "Contiene nucleo, mitocondrias y otras estructuras.";
                break;

            case 1:
                textoInfo.text =
                    "CELULA VEGETAL\n" +
                    "Es la unidad basica de las plantas. " +
                    "Posee pared celular, cloroplastos y una gran vacuola.";
                break;

            case 2:
                textoInfo.text =
                    "NUCLEO\n" +
                    "Controla las actividades de la celula " +
                    "y contiene el material genetico (ADN).";
                break;

            case 3:
                textoInfo.text =
                    "MITOCONDRIA\n" +
                    "Produce gran parte de la energia que necesita " +
                    "la celula para funcionar.";
                break;
        }
    }
}
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager GM;

    [Header("Puntaje")]
    private int puntos = 0;
    public TextMeshProUGUI txtPuntos;

    [Header("Temporizador")]
    public float tiempo = 120f;
    public TextMeshProUGUI txtTiempo;
    private bool terminado = false;

    private void Awake()
    {
        if (GM == null) GM = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        ActualizarPuntos();
    }

    private void Update()
    {
        if (!terminado && tiempo > 0)
        {
            tiempo -= Time.deltaTime;
            ActualizarTiempo();

            if (tiempo <= 0)
            {
                Terminar();
            }
        }
    }

    public void SumarPunto()
    {
        if (terminado) return;
        puntos++;
        ActualizarPuntos();
    }

    private void ActualizarPuntos()
    {
        if (txtPuntos != null)
            txtPuntos.text = "Puntos: " + puntos.ToString();
    }

    private void ActualizarTiempo()
    {
        if (txtTiempo != null)
        {
            int mins = Mathf.FloorToInt(tiempo / 60);
            int segs = Mathf.FloorToInt(tiempo % 60);
            txtTiempo.text = string.Format("{0:00}:{1:00}", mins, segs);
        }
    }

    private void Terminar()
    {
        tiempo = 0;
        terminado = true;
        StartCoroutine(ProcesoFin());
    }

    private IEnumerator ProcesoFin()
    {
        if (PlayFabManager.Instance != null)
        {
            PlayFabManager.Instance.UpdateScoreFromGame(puntos);
        }

        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("Leaderboards");
    }
}
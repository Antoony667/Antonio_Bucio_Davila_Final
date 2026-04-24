using UnityEngine;
using TMPro;

public class LeaderboardRow : MonoBehaviour
{
    public TextMeshProUGUI rankingNumero;
    public TextMeshProUGUI nombreJugador;
    public TextMeshProUGUI score;
    
    public void Setup(int position, string nombre, int puntaje, bool esElJugadorActual)
    {
     
        if (rankingNumero != null)
            rankingNumero.text = position.ToString();

     
        if (nombreJugador != null)
            nombreJugador.text = nombre;

     
        if (score != null)
            score.text = puntaje.ToString();
      
      
    }
}
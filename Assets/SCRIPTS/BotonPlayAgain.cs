using UnityEngine;
using UnityEngine.SceneManagement;

public class BotonPlayAgain : MonoBehaviour
{
    public void CargarGameScene()
    {
        SceneManager.LoadScene("GameScene");
    }
}
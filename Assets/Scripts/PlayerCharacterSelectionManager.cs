using UnityEngine;

public class PlayerCharacterSelectionManager : MonoBehaviour
{
    [SerializeField] GameObject scoreCanvas;
    [SerializeField] GameObject dinoCharacterSprite;
    [SerializeField] GameObject frogCharacterSprite;
    void Start()
    {
        Time.timeScale = 0;

    }
    void BeginGame()
    {
        Time.timeScale = 1;
        ActivatePlayerScoreCanvas();
        ActivatePlayerCharacterSelectionCanvas();
    }

    private void ActivatePlayerScoreCanvas()
    {
        scoreCanvas.SetActive(true);
    }

    private void ActivatePlayerCharacterSelectionCanvas()
    {
        gameObject.SetActive(false);
    }


    public void ChooseDinoCharacter()
    {
        dinoCharacterSprite.SetActive(true);
        BeginGame();

    }

    public void ChooseFrogCharacter()
    {
        frogCharacterSprite.SetActive(true);
        BeginGame();

    }
}

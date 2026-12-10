using TMPro;
using UnityEngine;
using static Gamemanager;

public class Buttoncontrols : MonoBehaviour
{
    [SerializeField] private Gamemanager gameManager;
    [SerializeField] private GameObject endScreen;
    [SerializeField] private GameObject RecipeTextBox;
    [SerializeField] private GameObject startScreen;
    [SerializeField] private GameObject recipeScreen;
    [SerializeField] private TextMeshProUGUI RecipeText;
    public void StartButton()
    {
        /*Debug.Log("Choosing random recipe from list");
        gameManager.SelectRecipe();
        Debug.Log("Fidning steps lists for chosen recipe");
        RecipeText.text = gameManager.currentRecipeText;
        Debug.Log("Setting recipe text and image to chosen recipe text and image");
        RecipeText.text = gameManager.currentRecipeText;
        Debug.Log("Start screen turned off");
        startScreen.SetActive(false); 
        recipeScreen.SetActive(true);*/
        if (!gameManager.SelectRecipe())
        {
            Debug.Log("There are no more recipes to play!");
            return;
        }
        RecipeText.text = gameManager.currentRecipeText;
        startScreen.SetActive(false);
        recipeScreen.SetActive(true);
    }
    public void FinishedReadingRecipe()
    {
        gameManager.PrepareRecipeProcess();
        Debug.Log("Finished reding the recipe, now turning recipe screen off, and initiating subsequent minigames/processes");
        recipeScreen.SetActive(false);
    }
    public void FinisheRecipeMoveToEnd()
    {
        gameManager.CompleteCurrentRecipe();
        gameManager.ResetGameLoop();
        endScreen.SetActive(true);
        gameManager.CalculatePlayersFinalScore();
        Debug.Log("Prepare for end screen");
        endScreen.SetActive(true);
        GameObject background = transform.parent.parent.transform.GetChild(0).gameObject;
        GameObject recipeStep = transform.parent.parent.gameObject;
        GameObject button = transform.parent.gameObject;
        button.SetActive(false);
        recipeStep.SetActive(false);
    }
    public void FinishRecipeMoveToNext()
    {
        gameManager.NextStep();
        Debug.Log("Initiate next step in recipe");
        GameObject background = transform.parent.parent.transform.GetChild(0).gameObject;
        GameObject recipeStep = transform.parent.parent.gameObject;
        GameObject button = transform.parent.gameObject;
        button.SetActive(false);
        recipeStep.SetActive(false);
    }
    public void EndGame()
    {
        Debug.Log("End game");
        Application.Quit();
    }
    public void ResetGames()
    {
        Debug.Log("Resetting game settings");
        gameManager.ResetGameLoop();
        endScreen.SetActive(false);
        startScreen.SetActive(true);
        recipeScreen.SetActive(false);
    }
}

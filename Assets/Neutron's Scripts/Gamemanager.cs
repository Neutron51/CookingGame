using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Gamemanager : MonoBehaviour
{
    [System.Serializable]
    public class Recipes
    {
        public bool HasBeenDone = false;
        public string RecipeText;
        public string Recipe;
        public List<string> CookingSteps;
    }
    [SerializeField] private bool InitialInstance = false;
    [SerializeField] List<GameObject> RecipeSteps = new List<GameObject>();
    [SerializeField] private GameObject startScreen;
    [SerializeField] private GameObject recipeScreen;
    [SerializeField] private GameObject[] EarnedStars;
    [SerializeField] private GameObject[] UnearnedStars;
    [SerializeField] private Recipes currentRecipe;
    [SerializeField] private int currentStep;
    public string currentRecipeText;
    public List<Recipes> recipes;
    [SerializeField] private Touchscreenbehavior miniGameType1;
    [SerializeField] private Odotaminipeli miniGameType2;
    [SerializeField] private PainaMinipeli miniGameType3;
    [SerializeField] private Reaction_time_minigame miniGameType4;
    private int final_total_stars_awarded;
    private int totalPoints;
    private int finalStarRating;
    public bool SelectRecipe()
    {
        List<Recipes> availableRecipes = recipes.FindAll(recipe => recipe != null && !recipe.HasBeenDone);
        if (availableRecipes.Count == 0)
        {
            Debug.Log("All recipes have been completed!");
            return false;
        }
        currentRecipe = availableRecipes[Random.Range(0, availableRecipes.Count)];
        currentRecipeText = currentRecipe.RecipeText;
        currentStep = 0;
        InitialInstance = false;
        RecipeSteps.Clear();
        return true;
        /*currentRecipe = recipes[Random.Range(0, recipes.Count)];
        while (currentRecipe.HasBeenDone)
        {
            currentRecipe = recipes[Random.Range(0, recipes.Count)];
        }
        currentRecipeText = currentRecipe.RecipeText;
        currentRecipe.HasBeenDone = true;
        currentStep = 0;*/
    }
    public void NextStep()
    {
        currentStep++;
        InitialInstance = true;
        PrepareRecipeProcess();
    }
    public void PrepareRecipeProcess()
    {
        Debug.Log("Start");
        if (!InitialInstance)
        {
            Debug.Log("Prepare recipe process 1");
            string RecipeName = currentRecipe.Recipe;
            GameObject RecipeProcessGameObject = GameObject.Find(RecipeName);
            foreach (Transform child in RecipeProcessGameObject.transform)
            {
                RecipeSteps.Add(child.gameObject);
                Debug.Log("Added child as a step");
            }
            RecipeSteps[0].SetActive(true);
        }
        else if (currentStep >= RecipeSteps.Count)
        {
            Debug.Log("Recipe finished");
        }
        else if (currentStep < RecipeSteps.Count)
        {
            RecipeSteps[currentStep].SetActive(true);
        }
    }
    /*public void FinishRecipeStep1()
     {
         StartCoroutine(FinishRecipeProcess(RecipeSteps[0]));
         //RecipeSteps[0].transform.GetChild(1).gameObject.SetActive(true);
         Debug.Log("Initiate next step in recipe 1");
     }
     public void FinishRecipeStep2()
     {
         StartCoroutine(FinishRecipeProcess(RecipeSteps[1]));
         //RecipeSteps[1].transform.GetChild(1).gameObject.SetActive(true);
         Debug.Log("Initiate next step in recipe 2");
     }
     public void FinishRecipeStep3()
     {
         StartCoroutine(FinishRecipeProcess(RecipeSteps[2]));
         //RecipeSteps[2].transform.GetChild(1).gameObject.SetActive(true);
         Debug.Log("Initiate next step in recipe 3");
     }

    public void FinishRecipeStep4()
    {
        StartCoroutine(FinishRecipeProcess(RecipeSteps[3]));
        //RecipeSteps[3].transform.GetChild(1).gameObject.SetActive(true);
        Debug.Log("Initiate next step in recipe 4");
    }*/
    public void FinishCurrentRecipeStep()
    {
        if (currentStep >= 0 && currentStep < RecipeSteps.Count)
        {
            StartCoroutine(FinishRecipeProcess(RecipeSteps[currentStep]));
            Debug.Log("Finishing recipe step: " + currentStep);
        }
    }

    public void ResetGameLoop()
    {
        startScreen.SetActive(true);
        recipeScreen.SetActive(true);
        InitialInstance = false;
        currentRecipe = null;
        currentRecipeText = null;
        miniGameType1.ResetGameMinigame();
        miniGameType2.ResetGameMinigame();
        miniGameType3.ResetGameMinigame();
        miniGameType4.ResetGameMinigame();
    }
    public void CalculatePlayersFinalScore()
    {
        totalPoints = 0;
        foreach (GameObject steps in RecipeSteps)
        {
            MiniGameScore minigame = steps.GetComponentInChildren<MiniGameScore>(true);
            if (minigame != null)
            {
                totalPoints += minigame.GetScore();
            }
        }
        finalStarRating = totalPoints / 3;
        finalStarRating = Mathf.RoundToInt(finalStarRating);
        AwardPlayerWithFinalAmountOfPoints();
        Debug.Log("Player Points Awarded");
    }
    public void CompleteCurrentRecipe()
    {
        if (currentRecipe != null)
        {
            CalculatePlayersFinalScore();
            currentRecipe.HasBeenDone = true;
        }
    }
    public void AwardPlayerWithFinalAmountOfPoints()
    {
        if (finalStarRating == 3)
        {
            EarnedStars[0].SetActive(true);
            EarnedStars[1].SetActive(true);
            EarnedStars[2].SetActive(true);
        }
        if (finalStarRating == 2)
        {
            EarnedStars[0].SetActive(true);
            EarnedStars[1].SetActive(true);
            UnearnedStars[2].SetActive(true);
        }
        if (finalStarRating == 1)
        {
            EarnedStars[0].SetActive(true);
            UnearnedStars[1].SetActive(true);
            UnearnedStars[2].SetActive(true);
        }
        if (finalStarRating == 0)
        {
            UnearnedStars[0].SetActive(true);
            UnearnedStars[1].SetActive(true);
            UnearnedStars[2].SetActive(true);
        }
        Debug.Log("Stars activated");
    }
    private IEnumerator FinishRecipeProcess(GameObject step)
    {
        Animator animation = step.GetComponentInChildren<Animator>(true);
        if (animation != null)
        {
            animation.SetTrigger("Trigger");
            while (animation.GetCurrentAnimatorStateInfo(0).IsName("Start"))
            {
                yield return null;
            }
            while (animation.IsInTransition(0) ||
                   animation.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
            {
                yield return null;
            }
        }
        step.transform.GetChild(1).gameObject.SetActive(true);
        Debug.Log("Done");
    }
}

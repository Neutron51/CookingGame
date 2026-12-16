using UnityEngine;
using UnityEngine.UI;

public class PainaMinipeli : MonoBehaviour
{
    public float tapDistance = 10f;
    public float moveSpeed = 10f;

    public Slider slider;
    public Image sliderFill;

    public Color lowColor = Color.red;
    public Color highColor = Color.green;

    public AudioSource SFX;
    public AudioClip successSound;
    public AudioClip awwSound;

    private bool hasSucceeded = false;
    private bool hasFailed = false;

    [SerializeField] private Gamemanager gameManager;

    void Start()
    {
        slider.minValue = 0f;
        slider.maxValue = 100f;
        slider.value = 20f;

        slider.interactable = false;
    }

    void Update()
    {
        float t = Mathf.InverseLerp(20f, 80f, slider.value);

        Color targetColor = Color.Lerp(lowColor, highColor, t);

        sliderFill.color = Color.Lerp(sliderFill.color, targetColor, Time.deltaTime * 3f);

        GetComponent<Slider>().enabled = true;

        if (hasSucceeded == true)
        {
            gameManager.FinishRecipeStep3();
            return;
        }

        if (hasFailed == true)
        {
            gameManager.FinishRecipeStep3();
            return;
        }

        slider.value -= moveSpeed * Time.deltaTime;

        if (slider.value <= 0f)
        {
            slider.value = 0f;
            hasFailed = true;

            SFX.PlayOneShot(awwSound);

            Debug.Log("You Lose!");
        }

        if (slider.value >= 100f)
        {
            slider.value = 100f;
            hasSucceeded = true;
            Debug.Log("You Win!");
        }
    }

    public void ButtonTap()
    {
        if (hasSucceeded == true)
        {
            return;
        }

        if (hasFailed == true)
        {
            return;
        }

        slider.value += tapDistance;

        if (slider.value >= 100f)
        {
            slider.value = 100f;
            hasSucceeded = true;

            SFX.PlayOneShot(successSound);

            Debug.Log("You Win!");
        }
    }

    public void ResetGameMinigame()
    {
        hasSucceeded = false;
        hasFailed = false;

        slider.value = 20f;

        sliderFill.color = lowColor;

        slider.enabled = true;

        Debug.Log("Minigame restarted!");
    }
}
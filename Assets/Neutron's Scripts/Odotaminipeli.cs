using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class Odotaminipeli : MonoBehaviour
{
    public float moveSpeed = 10f;

    public Slider slider;
    public Image sliderFill;

    public Color lowColor = Color.red;
    public Color highColor = Color.green;

    public float perfectMin = 75f;
    public float perfectMax = 85f;
    public float perfectValue = 80f;
    public float perfectTolerance = 100f;
    public float overTheLine = 100f;

    public AudioSource drumrollSource;
    public AudioClip drumrollSound;
    public AudioClip successSound;
    public AudioClip awwSound;

    public float maxDrumrollVolume = 0.6f;
    public float minDrumrollVolume = 0f;

    private float Target;
    private Color targetColor;

    private bool hasSucceeded = false;
    private bool hasFailed = false;
    private bool hasStopped = false;

    [SerializeField] private Gamemanager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        slider.minValue = 0f;
        slider.maxValue = 100f;
        slider.value = 0.01f;

        slider.interactable = false;

        drumrollSource.clip = drumrollSound;
        drumrollSource.loop = true;
        drumrollSource.volume = minDrumrollVolume;
        drumrollSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        if (hasStopped)
        {
            return;
        }

        slider.value += moveSpeed * Time.deltaTime;

        if (slider.value <= perfectValue)
        {
            Target = Mathf.InverseLerp(0f, perfectValue, slider.value);
            targetColor = Color.Lerp(lowColor, highColor, Target);
        }
        else
        {
            Target = Mathf.InverseLerp(perfectValue, slider.maxValue, slider.value);
            targetColor = Color.Lerp(highColor, lowColor, Target);
        }

        sliderFill.color = Color.Lerp(sliderFill.color, targetColor, Time.deltaTime * 3f);

        if (slider.value <= perfectValue)
        {
            Target = Mathf.InverseLerp(0f, perfectValue, slider.value);

            drumrollSource.volume = Mathf.Lerp(minDrumrollVolume, maxDrumrollVolume, Target);
        }
        else
        {
            Target = Mathf.InverseLerp(perfectValue, slider.maxValue, slider.value);

            drumrollSource.volume = Mathf.Lerp(maxDrumrollVolume, minDrumrollVolume, Target);
        }
    }
    public void ButtonTap()
    {
        if (hasStopped)
        {
            return;
        }

        hasStopped = true;
        drumrollSource.Stop();

        float currentValue = slider.value;

        if (currentValue >= perfectMin && currentValue <= perfectMax)
        {
            hasSucceeded = true;

            Debug.Log("PERFECT SCORE!");

            drumrollSource.PlayOneShot(successSound);

            //gameManager.FinishRecipeStep2();
        }
        else
        {
            hasFailed = true;

            drumrollSource.PlayOneShot(awwSound);

            if (currentValue < perfectMin)
            {
                Debug.Log("You Lose! Too Early!");
            }
            else
            {
                Debug.Log("You Lose! Too Late!");
            }

            //gameManager.FinishRecipeStep2();
        }
    }

    public void RestartMinigame()
    {
        hasSucceeded = false;
        hasFailed = false;
        hasStopped = false;

        slider.value = 0.01f;

        sliderFill.color = lowColor;

        slider.enabled = true;

        drumrollSource.volume = minDrumrollVolume;
        drumrollSource.Play();

        Debug.Log("Minigame restarted!");
    }
}

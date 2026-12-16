using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class Odotaminipeli : MonoBehaviour, ResetGameMinigame, MiniGameScore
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
    [SerializeField] private float max_timer_time;
    [SerializeField] private float current_timer_time;
    [SerializeField] private float star_one;
    [SerializeField] private float star_two;
    [SerializeField] private float star_three;
    [SerializeField] private GameObject timer_clock_hand;
    [SerializeField] private GameObject[] earned_stars;
    [SerializeField] private GameObject[] unearned_stars;
    private bool goalReached = false;
    public int amount_of_points;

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
        MinigameTimerSetup();
    }

    // Update is called once per frame
    void Update()
    {
        if (goalReached)
            return;
        current_timer_time += Time.deltaTime;
        current_timer_time = Mathf.Min(current_timer_time, max_timer_time);
        SyncClockhandWithTimer();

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
        if (hasStopped || current_timer_time == max_timer_time)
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

            gameManager.FinishCurrentRecipeStep();
            CheckPlayerScoreAndAwardStars();
            goalReached = true;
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
            gameManager.FinishCurrentRecipeStep();
            CheckPlayerScoreAndAwardStars();
            goalReached = true;
        }
    }

    public void ResetGameMinigame()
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
    private void SyncClockhandWithTimer()
    {
        float timePercentage = current_timer_time / max_timer_time;
        float rotation = timePercentage * 360f;
        timer_clock_hand.transform.localRotation = Quaternion.Euler(0f, 0f, -rotation);
    }
    private void MinigameTimerSetup()
    {
        current_timer_time = 0f;
        star_one = max_timer_time * 0.75f;
        star_two = max_timer_time * 0.85f;
        star_three = max_timer_time * 0.90f;
    }
    private void CheckPlayerScoreAndAwardStars()
    {
        amount_of_points = 0;
        if (hasFailed == true)
        {
            amount_of_points = 0;
        }
        else if (current_timer_time <= star_three)
        {
            amount_of_points = 3;
        }
        else if (current_timer_time <= star_two)
        {
            amount_of_points = 2;
        }
        else if (current_timer_time <= star_one)
        {
            amount_of_points = 1;
        }
        AwardPlayerStars();
    }
    private void AwardPlayerStars()
    {
        for (int i = 0; i < 3; i++)
        {
            earned_stars[i].SetActive(amount_of_points > i);
            unearned_stars[i].SetActive(amount_of_points <= i);
        }
    }
    public int GetScore()
    {
        return amount_of_points;
    }
}

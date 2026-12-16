using UnityEngine;
using UnityEngine.UI;

public class PainaMinipeli : MonoBehaviour, ResetGameMinigame, MiniGameScore
{
    public float tapDistance = 10f;
    public float moveSpeed = 10f;

    public Slider slider;
    public Image sliderFill;

    public Color lowColor = Color.red;
    public Color highColor = Color.green;
    private bool hasFinished = false;
    private bool hasSucceeded = false;
    private bool hasFailed = false;

    [SerializeField] private Gamemanager gameManager;
    [SerializeField] private float max_timer_time;
    [SerializeField] private float current_timer_time;
    [SerializeField] private float star_one;
    [SerializeField] private float star_two;
    [SerializeField] private float star_three;
    [SerializeField] private GameObject timer_clock_hand;
    [SerializeField] private GameObject[] earned_stars;
    [SerializeField] private GameObject[] unearned_stars;
    [SerializeField] private AnimationClip stepAnimation;
    private bool goalReached = false;
    public int amount_of_points;

    void Start()
    {
        slider.minValue = 0f;
        slider.maxValue = 100f;
        slider.value = 20f;
        MinigameTimerSetup();
    }

    void Update()
    {
        if (goalReached)
            return;
        current_timer_time += Time.deltaTime;
        current_timer_time = Mathf.Min(current_timer_time, max_timer_time);
        SyncClockhandWithTimer();

        float t = Mathf.InverseLerp(20f, 80f, slider.value);

        Color targetColor = Color.Lerp(lowColor, highColor, t);

        sliderFill.color = Color.Lerp(sliderFill.color, targetColor, Time.deltaTime * 3f);

        GetComponent<Slider>().enabled = true;


        if (hasFinished )
        {
            return;
        }
        if (hasSucceeded || hasFailed )
        {
            CheckPlayerScoreAndAwardStars();
            gameManager.FinishRecipeStep3();
            hasFinished = true;
            return;
        }

        /*if (hasSucceeded == true)
        {
            gameManager.FinishRecipeStep3();
            return;
        }

        if (hasFailed == true)
        {
            gameManager.FinishRecipeStep3();
            return;
        }*/

        slider.value -= moveSpeed * Time.deltaTime;

        if (slider.value <= 0f)
        {
            slider.value = 0f;
            hasFailed = true;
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
            Debug.Log("You Win!");
        }
    }

    public void ResetGameMinigame()
    {
        hasSucceeded = false;
        hasFailed = false;
        hasFinished = false;

        slider.value = 20f;

        sliderFill.color = lowColor;

        slider.enabled = true;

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
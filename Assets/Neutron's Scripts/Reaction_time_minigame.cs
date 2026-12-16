using UnityEngine;

public class Reaction_time_minigame : MonoBehaviour, ResetGameMinigame, MiniGameScore
{
    public Transform pointA;
    public Transform pointB;
    public RectTransform safeZone;
    public float moveSpeed = 100f;

    public RectTransform background;

    public GameObject[] Hearts;

    public int maxSuccesses = 3;

    public AudioSource audioSource;
    public AudioClip successSound;
    public AudioClip awwSound;

    public ParticleSystem[] successParticles;

    private RectTransform pointerTransform;
    private Vector3 targetPosition;

    private int currentHearts;
    private int successCount = 0;
    private bool hasFinished = false;
    private bool hasSucceeded = false;
    private bool hasFailed = false;

    private Vector3 startingPosition;
    private Vector2 startingSafeZonePosition;

    [SerializeField] private Gamemanager gamemanager;
    [SerializeField] private float max_timer_time;
    [SerializeField] private float current_timer_time;
    [SerializeField] private float star_one;
    [SerializeField] private float star_two;
    [SerializeField] private float star_three;
    private bool goalReached = false;
    public int amount_of_points;
    [SerializeField] private GameObject timer_clock_hand;
    [SerializeField] private GameObject[] earned_stars;
    [SerializeField] private GameObject[] unearned_stars;
    void Start()
    {
        pointerTransform = GetComponent<RectTransform>();
        currentHearts = Hearts.Length;

        startingPosition = pointerTransform.position;
        startingSafeZonePosition = safeZone.anchoredPosition;

        targetPosition = pointB.position;
        MinigameTimerSetup();
    }

    void Update()
    {
        if (goalReached)
            return;
        current_timer_time += Time.deltaTime;
        current_timer_time = Mathf.Min(current_timer_time, max_timer_time);
        SyncClockhandWithTimer();

        if (hasSucceeded == true)
        {
            return;
        }

        if (hasFailed == true)
        {
            return;
        }

        pointerTransform.position = Vector3.MoveTowards(pointerTransform.position,targetPosition,moveSpeed * Time.deltaTime);

        if (Vector3.Distance(pointerTransform.position, pointA.position) < 0.1f)
        {
            targetPosition = pointB.position;
        }
        else if (Vector3.Distance(pointerTransform.position, pointB.position) < 0.1f)
        {
            targetPosition = pointA.position;
        }
    }

    public void CheckSuccess()
    {
        if (hasSucceeded == true)
        {
            return;
        }

        if (hasFailed == true)
        {
            return;
        }

        if (RectTransformUtility.RectangleContainsScreenPoint(safeZone,pointerTransform.position,null))
        {


            Debug.Log("Success!");

            audioSource.PlayOneShot(successSound);

            foreach (ParticleSystem particle in successParticles)
            {
                if (particle != null)
                {
                    particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    particle.Play(true);

                    Debug.Log("Confetti particle played: " + particle.name);
                }
            }

            successCount++; 

            if (successCount >= maxSuccesses)
            {
                WinGame();
                return;
            }

            MoveSafeZone();
        }
        else
        {
            Debug.Log("Fail!");

            audioSource.PlayOneShot(awwSound);

            LoseHeart();
        }
    }

    void LoseHeart()
    {
        currentHearts--;

        if (currentHearts >= 0)
        {
            Hearts[currentHearts].SetActive(false);
        }

        if (currentHearts <= 0)
        {
            LoseGame();
        }
    }

    void MoveSafeZone()
    {
        float halfWidth = background.rect.width / 2f;
        float safeHalfWidth = safeZone.rect.width / 2f;
        float randomX = Random.Range(-halfWidth + safeHalfWidth,halfWidth - safeHalfWidth);

        Vector2 newPosition = safeZone.anchoredPosition;

        newPosition.x = randomX;

        safeZone.anchoredPosition = newPosition;

        Debug.Log("Safe zone moved!");
    }

    void WinGame()
    {
        goalReached = true;
        hasSucceeded = true;
        CheckPlayerScoreAndAwardStars();
        gamemanager.FinishCurrentRecipeStep();
        Debug.Log("Minigame Complete!");
    }

    void LoseGame()
    {
        goalReached = true;
        hasFailed = true;
        CheckPlayerScoreAndAwardStars();
        gamemanager.FinishCurrentRecipeStep();
        Debug.Log("Minigame Failed!");
    }

    public void ResetGameMinigame()
    {
        hasSucceeded = false;
        hasFailed = false;

        successCount = 0;
        currentHearts = Hearts.Length;

        foreach (GameObject heart in Hearts)
        {
            heart.SetActive(true);
        }

        //pointerTransform.position = startingPosition;

        targetPosition = pointB.position;

        safeZone.anchoredPosition = startingSafeZonePosition;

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
        Debug.Log(amount_of_points);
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

using UnityEngine;

public class Reaction_time_minigame : MonoBehaviour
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

    void Start()
    {
        pointerTransform = GetComponent<RectTransform>();
        currentHearts = Hearts.Length;

        startingPosition = pointerTransform.position;
        startingSafeZonePosition = safeZone.anchoredPosition;

        targetPosition = pointB.position;
    }

    void Update()
    {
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
        hasFailed = true;
        gamemanager.FinishRecipeStep4();
        Debug.Log("Minigame Complete!");
    }

    void LoseGame()
    {
        hasFailed = true;
        gamemanager.FinishRecipeStep4();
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

        pointerTransform.position = startingPosition;

        targetPosition = pointB.position;

        safeZone.anchoredPosition = startingSafeZonePosition;

        Debug.Log("Minigame restarted!");
    }
}

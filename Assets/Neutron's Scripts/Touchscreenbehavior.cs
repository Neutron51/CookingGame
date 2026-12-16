using UnityEngine;
using UnityEngine.EventSystems;

public class Touchscreenbehavior : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler, ResetGameMinigame, MiniGameScore
{
    [SerializeField] private GameObject timer_clock_hand;
    [SerializeField] private GameObject[] earned_stars;
    [SerializeField] private GameObject[] unearned_stars;
    [SerializeField] private Gamemanager gamemanager;
    [SerializeField] private Transform target;
    [SerializeField] private float goalRotation;
    [SerializeField] private float currentRotations;
    [SerializeField] private float max_timer_time;
    [SerializeField] private float current_timer_time;
    [SerializeField] private float star_one;
    [SerializeField] private float star_two;
    [SerializeField] private float star_three;
    private Vector2 lastDirection;
    private bool goalReached = false;
    public int amount_of_points;
    private void Start()
    {
        MinigameTimerSetup();
    }
    private void Update()
    {
        if (goalReached)
            return;
        current_timer_time += Time.deltaTime;
        current_timer_time = Mathf.Min(current_timer_time, max_timer_time);
        SyncClockhandWithTimer();
        if (currentRotations >= goalRotation || current_timer_time == max_timer_time)
        {
            goalReached = true;
            gamemanager.FinishCurrentRecipeStep();
            CheckPlayerScoreAndAwardStars();
            Debug.Log("Goal reached, minigame finished");
            Debug.Log("Goal rotation reset");
        }
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (target == null)
            target = transform;
        Vector2 center = RectTransformUtility.WorldToScreenPoint(eventData.pressEventCamera, target.position);
        //Vector2 center = Camera.main.WorldToScreenPoint(target.position);
        lastDirection = eventData.position - center;
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (target == null)
        {
            return;
        }
        Vector2 center = RectTransformUtility.WorldToScreenPoint(eventData.pressEventCamera,target.position);
        //Vector2 center = Camera.main.WorldToScreenPoint(target.position);
        Vector2 currentDirection = eventData.position - center;
        if (lastDirection.sqrMagnitude < 0.001f || currentDirection.sqrMagnitude < 0.001f)
        {
            return;
        }
        float angle = Vector2.SignedAngle(lastDirection, currentDirection);
        target.Rotate(0f, 0f, angle);
        //target.Rotate(0f, angle, 0f);
        currentRotations += Mathf.Abs(angle);
        lastDirection = currentDirection;
    }
    public void OnEndDrag(PointerEventData eventData)
    {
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
        if (current_timer_time <= star_one)
        {
            amount_of_points = 1;
        }
        if (current_timer_time <= star_two)
        {
            amount_of_points = 2;
        }
        if (current_timer_time <= star_three)
        {
            amount_of_points = 3;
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
    public void ResetGameMinigame()
    {
        goalReached = false;
        currentRotations = 0f;
        current_timer_time = 0f;
        lastDirection = Vector2.zero;
        MinigameTimerSetup();
        timer_clock_hand.transform.localRotation = Quaternion.identity;
        foreach (GameObject star in earned_stars)
        {
            star.SetActive(false);
        }
        foreach (GameObject star in unearned_stars)
        {
            star.SetActive(false);
        }
    }
    public int GetScore()
    {
        return amount_of_points;
    }
}

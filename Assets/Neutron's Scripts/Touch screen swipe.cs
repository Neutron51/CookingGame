using UnityEngine;
using UnityEngine.EventSystems;

public class Touchscreenswipe : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public int Points;
    public GameObject[] Steps;
    [SerializeField] private int currentSteps;
    [SerializeField] private GameObject currentStepObject;
    [SerializeField] private string[] direction = { "Left", "Right", "Down", "Up" };
    [SerializeField] private string currentDirection;
    [SerializeField] private float minimumDragDistance;
    private Vector2 startPoint;
    private Vector2 endPoint;
    private void Start()
    {
        if (Steps.Length > 0)
        {
            PlayCurrentStep();
        }
    }
    private void PlayCurrentStep()
    {
        currentStepObject = Instantiate(Steps[currentSteps], transform);
        currentStepObject.name = Steps[currentSteps].name;
    }
    private void CheckSwipeDirection()
    {
        if (currentDirection == Steps[currentSteps].name)
        {
            Destroy(currentStepObject);
            currentSteps++;
            if (currentSteps < Steps.Length)
            {
                PlayCurrentStep();
            }
            else
            {
                Debug.Log("All steps completed!");
            }
        }
        else
        {
            Debug.Log("Wrong direction!");
        }
    }
    public string DetectDirectionOfSwipeInput()
    {
        Vector2 swipeDifference = endPoint - startPoint;
        if (swipeDifference.magnitude < minimumDragDistance)
        {
            return "none";
        }
        if (Mathf.Abs(swipeDifference.x) > Mathf.Abs(swipeDifference.y))
        {
            if (swipeDifference.x < 0)
            {
                return direction[0];
            }
            else
            {
                return direction[1];
            }
        }
        else
        {
            if (swipeDifference.y < 0)
            {
                return direction[2];
            }
            else
            {
                return direction[3];
            }
        }
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        startPoint = eventData.position;
        Debug.Log("Start of drag");
    }
    public void OnDrag(PointerEventData eventData)
    {
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        endPoint = eventData.position;
        currentDirection = DetectDirectionOfSwipeInput();
        Debug.Log("Swipe direction: " + currentDirection);
        CheckSwipeDirection();
    }
}
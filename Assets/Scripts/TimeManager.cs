using UnityEngine;
using System.Collections;

public class TimeManager : MonoBehaviour
{
    private static TimeManager instance;
    public static TimeManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<TimeManager>();
                if (instance == null)
                {
                    GameObject go = new GameObject("TimeManager");
                    instance = go.AddComponent<TimeManager>();
                }
            }
            return instance;
        }
    }

    private float originalTimeScale;
    private float originalFixedDeltaTime;
    private Coroutine timeSlowCoroutine;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    public void SlowTime(float slowAmount, float duration)
    {
        // Cancel any existing time slow effect
        if (timeSlowCoroutine != null)
        {
            StopCoroutine(timeSlowCoroutine);
        }

        timeSlowCoroutine = StartCoroutine(SlowTimeCoroutine(slowAmount, duration));
    }

    private IEnumerator SlowTimeCoroutine(float slowAmount, float duration)
    {
        // Store original values
        originalTimeScale = Time.timeScale;
        originalFixedDeltaTime = Time.fixedDeltaTime;

        // Set new time scale
        Time.timeScale = slowAmount;
        Time.fixedDeltaTime = Time.fixedDeltaTime * slowAmount;

        // Wait for the specified duration
        yield return new WaitForSecondsRealtime(duration);

        // Reset time scale
        Time.timeScale = originalTimeScale;
        Time.fixedDeltaTime = originalFixedDeltaTime;

        timeSlowCoroutine = null;
    }
} 
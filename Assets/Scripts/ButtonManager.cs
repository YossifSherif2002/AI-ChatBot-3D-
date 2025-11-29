using System.Collections;
using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    [SerializeField] private AudioSource the_lesson;
    [SerializeField] private Animator teacher_anim;

    [HideInInspector] public bool ispaused;

    private bool can_throw;


    private void Start()
    {
        can_throw = true;
    }

    public void PlayTheLesson()
    {
        if (!the_lesson.isPlaying)
        {
            ispaused = false;
            teacher_anim.SetBool("IsTalking", true);
            the_lesson.Play();
        }
    }


    private void Update()
    {
        if (the_lesson.time >= the_lesson.clip.length)
        {
            teacher_anim.SetBool("IsTalking", false);
        }
    }

    public void PauseTheLesson()
    {
        if (the_lesson.isPlaying)
        {
            ispaused = true;
            teacher_anim.SetBool("IsTalking", false);
            the_lesson.Pause();
        }
    }


    public void DoTheExpiriment()
    {
        if (can_throw)
        {
            teacher_anim.SetBool("IsTalking", false);
            teacher_anim.SetBool("IsThrowing", true);
            can_throw = false;
            StartCoroutine(ThrowingDelay());
        }
    }

    IEnumerator ThrowingDelay()
    {
        yield return new WaitForSeconds(2f);
        can_throw = true;
    }
}

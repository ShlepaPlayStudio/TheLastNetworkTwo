using UnityEngine;

public class StepSoundPlayer : MonoBehaviour
{
    [Header("ПЕРЕТАЩИ СЮДА 3 ЗВУКА ШАГОВ")]
    public AudioClip sound1;
    public AudioClip sound2;
    public AudioClip sound3;

    [Header("ПЕРЕТАЩИ СЮДА КОМПОНЕНТЫ ИГРОКА")]
    public CharacterController controller;
    public AudioSource audio;

    [Header("ИНТЕРВАЛ ШАГА (СКОРОСТЬ)")]
    public float stepDelay = 0.5f; 

    private float timer;
    private int lastPlayed = 0;

    void Update()
    {
        if (controller == null || audio == null || sound1 == null || sound2 == null || sound3 == null) return;

        bool moving = Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0;

        if (controller.isGrounded && moving)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                PlayNextSound();
                timer = stepDelay;
            }
        }
        else
        {
            timer = 0f;
        }
    }

    void PlayNextSound()
    {
        int next = 0;
        do { next = Random.Range(1, 4); } while (next == lastPlayed);

        if (next == 1) audio.clip = sound1;
        else if (next == 2) audio.clip = sound2;
        else if (next == 3) audio.clip = sound3;

        audio.Play();
        lastPlayed = next;
    }
}

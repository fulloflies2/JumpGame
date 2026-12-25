using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    private enum Anim { run, jump, idle, fall, doubleJump }
    private Anim state;
    private Anim? lastState;
    private Animator anim;
    private PlayerJump playerJump;
    private PlayerMove playerMove;
    private AudioSource audioSource;

    [SerializeField] private AudioClip runClip;
    [SerializeField] private AudioClip jumpClip;
    // Start is called before the first frame update
    void Start()
    {
        playerJump = GetComponent<PlayerJump>();
        playerMove = GetComponent<PlayerMove>();
        anim = GetComponent<Animator>();

        // 没有 AudioSource 就自动添加一个
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    // Update is called once per frame
    void Update()
    {
        // 空中时优先使用跳跃/下落状态，不让左右移动把 fall 覆盖成 run
        if (!playerJump.IsGround)
        {
            state = playerJump.rb.velocity.y > 0 ? playerJump.doubleJump ? Anim.doubleJump : Anim.jump : Anim.fall;
        }
        else if (playerMove.moveController != 0)
        {
            state = Anim.run;
        }
        else
        {
            state = Anim.idle;
        }

        anim.SetInteger("state", (int)state);
        PlayStateSound();
    }

    /// <summary>
    /// 根据当前动画状态播放对应音效，状态不变时不重复播放
    /// </summary>
    private void PlayStateSound()
    {
        if (lastState == state)
            return;

        lastState = state;

        if (audioSource == null)
            return;

        audioSource.Stop();

        AudioClip clip = GetClipByState(state);
        if (clip == null)
            return;

        audioSource.clip = clip;
        audioSource.loop = state == Anim.run;
        audioSource.Play();
    }

    private AudioClip GetClipByState(Anim targetState)
    {
        switch (targetState)
        {
            case Anim.run: return runClip;
            case Anim.jump: return jumpClip;
            default: return null;
        }
    }
}

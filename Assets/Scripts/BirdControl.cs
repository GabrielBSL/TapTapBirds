using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdControl : MonoBehaviour
{
    [SerializeField] private float waitingTouchHeightLimit;
    [SerializeField] private float waitingTouchAnimationSpeed;

    [SerializeField] private float jumpForce;
    [SerializeField] private float heightLimit;
    [SerializeField] private float fallSpeedLimit;

    [SerializeField] private float rotationUpLimit;
    [SerializeField] private float rotationDownLimit;
    [SerializeField] private float rotationSpeed;

    private Rigidbody2D rb2D;
    private bool isAlive = true;
    private bool isWaitingFirstTouch = true;

    private Animator animator;

    private void Awake()
    {
        TryGetComponent(out rb2D);
        TryGetComponent(out animator);

        rb2D.isKinematic = true;

        transform.LeanMoveY(transform.position.y + waitingTouchHeightLimit, waitingTouchAnimationSpeed)
            .setEaseInOutCubic()
            .setLoopPingPong();
    }

    private void Start()
    {
        UITouchInteraction.Instance.TouchResponse += Jump;
    }

    private void FixedUpdate()
    {
        if (isWaitingFirstTouch)
        {
            return;
        }

        VerticalMovement();
        BirdRotation();
    }

    private void BirdRotation()
    {
        if(rb2D.velocity.y > 0)
        {
            transform.Rotate(new Vector3(0, 0, 1) * (rotationSpeed * Time.deltaTime));
            transform.eulerAngles = new Vector3(0, 0, Mathf.Min(transform.eulerAngles.z, rotationUpLimit));
        }
        else
        {
            transform.Rotate(new Vector3(0, 0, -1) * (rotationSpeed * Time.deltaTime));

            if(transform.eulerAngles.z > 180)
            {
                transform.eulerAngles = new Vector3(0, 0, Mathf.Max(transform.eulerAngles.z, 360 + rotationDownLimit));
            }
        }
    }

    private void VerticalMovement()
    {
        if (!isAlive)
        {
            return;
        }

        rb2D.velocity = new Vector2(0, Mathf.Clamp(rb2D.velocity.y, -fallSpeedLimit, jumpForce));

        if (rb2D.velocity.y == -fallSpeedLimit)
        {
            animator.Play("BirdIdle");
        }
        else
        {
            animator.Play("BirdFly");
        }
    }

    public void Jump(bool value)
    {
        if (!isAlive)
        {
            return;
        }

        if(isWaitingFirstTouch)
        {
            isWaitingFirstTouch = false;
            LeanTween.cancel(gameObject);
        }

        rb2D.isKinematic = false;

        if (rb2D.position.y > heightLimit)
        {
            return;
        }

        rb2D.velocity = Vector2.zero;
        rb2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        AudioManager.Instance.PlayClip("wing");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isAlive)
        {
            return;
        }

        AudioManager.Instance.PlayClip("hit");
        SetGameoverValues();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Point"))
        {
            AudioManager.Instance.PlayClip("point");
            GameManager.Instance.AddPoint();
            return;
        }

        if (!isAlive)
        {
            return;
        }

        AudioManager.Instance.PlayClip("hit");
        AudioManager.Instance.PlayClip("die");
        SetGameoverValues();
    }

    private void SetGameoverValues()
    {
        isAlive = false;
        animator.Play("BirdIdle");
        GameManager.Instance.StartGameover();
        UITouchInteraction.Instance.TouchResponse -= Jump;
    }
}

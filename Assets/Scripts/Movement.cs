using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Movement : MonoBehaviour
{
    [Header("Stats")]
    public float speed = 5;
    public float jumpForce = 10;

    [Header("Sound effects")]
    public AudioClip jumpSound;
    public AudioClip landSound;
    public AudioClip walkSound;

    [Header("Ground Check")]
    public Transform groundCheck;     
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;    

    [Header("UI")]
    public TextMeshProUGUI scoreText;

    private int score = 0;
    private Rigidbody2D rb;
    private AudioSource audioSource;
    private bool isGrounded;
    private bool wasGrounded;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        Pralaimejai();
        wasGrounded = isGrounded;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (!wasGrounded && isGrounded)
        {
            audioSource.PlayOneShot(landSound);
        }

        Vector3 scalas = transform.localScale;
        float horizontal = Input.GetAxisRaw("Horizontal");
        Vector2 direction = new Vector2(horizontal, 0f);
        transform.Translate(direction * speed * Time.deltaTime);

        // Flip character
        if (horizontal < 0 && scalas.x > 0)
        {
            scalas.x *= -1;
            transform.localScale = scalas;
        }
        else if (horizontal > 0 && scalas.x < 0)
        {
            scalas.x *= -1;
            transform.localScale = scalas;
        }

        // Walking sound
        if (horizontal != 0)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.clip = walkSound;
                audioSource.loop = true;
                audioSource.Play();
            }
        }
        else if (audioSource.isPlaying && audioSource.clip == walkSound)
        {
            audioSource.Stop();
        }

        // Jump
        if (isGrounded && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
        {
            if (audioSource.isPlaying && audioSource.clip == walkSound)
            {
                audioSource.Stop();
            }
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            audioSource.PlayOneShot(jumpSound);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Draw ground check gizmo in scene view
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(groundCheck.position, groundCheckRadius);
        }
    }

    private void Pralaimejai()
    {
        if (transform.position.y < -10)
        {
            Debug.Log("Pralaimejai");
        }
    }
}
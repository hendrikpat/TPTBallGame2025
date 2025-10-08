using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float speed;
    public TMP_Text scoreText;
    public TMP_Text winText;
    public GameObject gate;
    private Rigidbody rb;
    public int score;
    public AudioSource coinSound;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        score = 0;
        SetscoreText();
        winText.text = "";
    }

    // Update is called once per frame
    void Update()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector3 inputDir = new Vector3(moveHorizontal, 0f, moveVertical);
        inputDir = Vector3.ClampMagnitude(inputDir, 1f); // Normalize diagonal input

        Vector3 targetVelocity = inputDir * speed;

        // Smoothly accelerate towards target velocity
        rb.velocity = Vector3.Lerp(rb.velocity, targetVelocity, 10f * Time.deltaTime);

        // When no input, decelerate faster by lerping towards zero velocity
        if (inputDir.magnitude < 0.1f)
        {
            rb.velocity = Vector3.Lerp(rb.velocity, Vector3.zero, 15f * Time.deltaTime);
        }

        // Restart level
        if (Input.GetKeyDown(KeyCode.R))
        {
            Application.LoadLevel(Application.loadedLevel);
        }
        // Quit game
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }



    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("coin"))
        {
            other.gameObject.SetActive(false);
            score++;
            coinSound.Play();
            SetscoreText();
            if (score >= 5)
            {
                gate.gameObject.SetActive(false);
            }
        }

        if (other.gameObject.CompareTag("danger"))
        {
            Application.LoadLevel(Application.loadedLevel);
        }

    }

    void SetscoreText()
    {
        scoreText.text = "Score:" + score.ToString();

        if (score >= 30)
        {
            winText.text = "gg u good. press R to restart or Esc to cry";
        }
    }
}



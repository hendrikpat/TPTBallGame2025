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
    private float timer = 0f;
    public TMP_Text timerText;
    private bool timerStarted = false;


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
        // Update timer only if game not finished and timer has started
        if (winText.text == "" && timerStarted)
        {
            timer += Time.deltaTime;
            UpdateTimerText();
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


    void FixedUpdate()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector3 inputDir = new Vector3(moveHorizontal, 0f, moveVertical);
        inputDir = Vector3.ClampMagnitude(inputDir, 1f);

        // Start timer when player moves for the first time
        if (!timerStarted && inputDir.magnitude > 0)
        {
            timerStarted = true;
        }

        Vector3 movement = inputDir * speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movement);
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

    void UpdateTimerText()
    {
        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);
        int milliseconds = Mathf.FloorToInt((timer * 1000) % 1000);

        timerText.text = string.Format("Time: {0:00}:{1:00}.{2:000}", minutes, seconds, milliseconds);
    }

    void SetscoreText()
    {
        scoreText.text = "Score:" + score.ToString();

        if (score >= 30)
        {
            winText.text = "gg u good. press R to restart or Esc to cry\nFinal Time: " + timerText.text;
        }
    }
}



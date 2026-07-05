using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BaloonController : MonoBehaviour
{
    private float upSpeed = 0.045f;
    static int score = 0;
    AudioSource audioSource;
    Vector2 startingPosition;
    public TextMeshProUGUI scoreText;
    

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        startingPosition = transform.position;
    }

   

    // Update is called once per frame
    void Update()
    {
        scoreText.text = score.ToString();
    }

    private void FixedUpdate()
    {
        transform.Translate(0, upSpeed, 0);

        if (transform.position.y >= 7)
        {
            score = 0;
            //SceneManager.LoadScene("Game");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        
    }


    private void OnMouseDown()
    {
        score++;
        audioSource.Play(); 
        SetBaloonPosition();

    }

    private void SetBaloonPosition()
    {
        float randomizedXPosition = Random.Range(startingPosition.x - 0.7f, startingPosition.x + 0.7f);
        float randomizedYPosition = Random.Range(-15f, -5.7f);
        transform.position = new Vector2(randomizedXPosition, randomizedYPosition);
    }

  


}

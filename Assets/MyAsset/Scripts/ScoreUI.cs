using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // <--忘れがち

public class ScoreUI : MonoBehaviour
{
    Text scoreText;
    public ScoreManager scoreManager;
    int lastScore = int.MinValue;

    // Start is called before the first frame update
    void Start()
    {
        scoreText = GetComponent<Text>();
        UiTheme.StyleScore(scoreText);
    }

    // Update is called once per frame
    void Update()
    {
        if (scoreManager.score == lastScore) return;
        lastScore = scoreManager.score;
        scoreText.text = UiTheme.ScoreLabel(lastScore);
    }
}

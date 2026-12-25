using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // <--忘れがち

public class ScoreUI : MonoBehaviour
{
    Text scoreText;
    public ScoreManager scoreManager;
    int shownScore = int.MinValue;

    // Start is called before the first frame update
    void Start()
    {
        scoreText = GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        if (scoreManager.score == shownScore) return;    //変化したときだけ更新
        shownScore = scoreManager.score;
        scoreText.text = "SCORE:" + scoreManager.score.ToString().PadLeft(8);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [System.NonSerialized]  //publicだがインスペクター上には表示しない
    public int score = 0;

    [System.NonSerialized]  //publicだがインスペクター上には表示しない
    public int numBuilding;

    public GameObject gameOverObj;

    float checkTimer = 0f;

    //ReloadScene reload;

    // Start is called before the first frame update
    void Start()
    {
        //reload = GetComponent<ReloadScene>();
    }

    // Update is called once per frame
    void Update()
    {
        // 毎フレームの全体検索は重いので0.5秒間隔で確認する
        checkTimer += Time.deltaTime;
        if (checkTimer < 0.5f) return;
        checkTimer = 0f;

        numBuilding = GameObject.FindGameObjectsWithTag("Building").Length;
        if (numBuilding == 0)
        {
            ShowGameOver();
        }
    }

    public void ShowGameOver()
    {
        gameOverObj.SetActive(true);
        Destroy(this);
    }
}

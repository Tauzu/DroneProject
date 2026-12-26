using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//敵を倒すミッション
//フェーズ1：1体の敵を倒す
//フェーズ2：敵発生装置が出現し、そこから敵が発生し続ける。敵全滅でクリア

public class Mission4 : Mission
{
    GameObject firstEnemy;
    GameObject enemyShip;

    int phase = 0;

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();

        message.text = VirtualInput.TouchMode ?
            "上空に敵出現！\n[視点]で視点切替。\n[射撃]で弾丸発射。" :
            "上空に敵出現！\n[右クリック]で視点切替。\n[左クリック]長押しで射撃。";

        firstEnemy = transform.Find("FirstEnemy").gameObject;
        firstEnemy.SetActive(true);
        phase = 1;

        enemyShip = transform.Find("EnemyShip").gameObject;

        audioSrc.Stop();
        BgmLoader.Cancel();

    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (firstEnemy == null && phase == 1)
        {
            enemyShip.SetActive(true);
            message.text = "敵発生装置出現！\n発見し破壊せよ！\n敵も駆逐せよ！";
            phase = 2;

        }
        else if(enemyShip == null && phase == 2){ complete = true; }

    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//コインを集めるミッション
//全て集めるとクリア

public class Mission2 : Mission
{
    float checkTimer = 0f;

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();

        message.text = VirtualInput.TouchMode ?
            "空中で[ホバー]を押す。\n左側をドラッグで移動して\nコインを集めよう！" :
            "空中で[Space]を2回押し、\nホバリング。[WASD]で移動して\nコインを集めよう！";

    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        // 毎フレームの全体検索は重いので0.5秒間隔で確認する
        checkTimer += Time.deltaTime;
        if (checkTimer >= 0.5f)
        {
            checkTimer = 0f;
            if (GameObject.FindGameObjectsWithTag("coin").Length == 0){ complete = true; }
        }
    }
}

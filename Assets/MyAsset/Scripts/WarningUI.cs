using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // <--忘れがち

public class WarningUI : MonoBehaviour
{
    Text warningText;
    Image panel;
    public ScoreManager scoreManager;
    int[] numBuilding = new int[2];
    float timeCounter;

    // Start is called before the first frame update
    void Start()
    {
        warningText = GetComponent<Text>();
        panel = UiTheme.StyleWarning(warningText);
        warningText.text = "";
        panel.enabled = false;
        numBuilding[1] = scoreManager.numBuilding;
        numBuilding[0] = numBuilding[1];
    }

    // Update is called once per frame
    void Update()
    {
        numBuilding[1] = scoreManager.numBuilding;
        if (numBuilding[1] < numBuilding[0])
        {
            warningText.text = "建物が破壊された！\n残り：" + numBuilding[1].ToString();
            timeCounter = 5f;
            panel.enabled = true;
        }

        if (panel.enabled)
        {
            timeCounter -= Time.deltaTime;
            if (timeCounter <= 0f)
            {
                warningText.text = "";
                panel.enabled = false;
            }
        }

        numBuilding[0] = numBuilding[1];

    }
}

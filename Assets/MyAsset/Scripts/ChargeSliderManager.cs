using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;   //Slider用

//弾丸のチャージ具合をスライダーで表現する。

public class ChargeSliderManager : MonoBehaviour
{
    Shooting shootingScript;

    public GameObject chargeSlider;
    Image fill;
    Slider slider;

    // Start is called before the first frame update
    void Start()
    {
        shootingScript = GameObject.Find("PlayerDrone").GetComponent<Shooting>();
        slider = chargeSlider.GetComponent<Slider>();
        fill = slider.fillRect.GetComponent<Image>();
        UiTheme.StyleCharge(slider);
    }

    // Update is called once per frame
    void Update()
    {
        chargeSlider.SetActive(shootingScript.isCharging);
        slider.value = shootingScript.gradLocation;

        fill.color = UiTheme.ChargeColor(shootingScript.gradLocation, shootingScript.isSpecial);
    }
}

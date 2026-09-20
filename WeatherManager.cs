using Enviro;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WeatherManager : MonoBehaviour
{
    //天气文本
    public TextMeshProUGUI weatherTxt;

    private float TimeOfDay;

    private bool Once = true;

    private void Update()
    {
        OncePerSecond();
    }

    private void OncePerSecond()
    {
        if (Once)
        {
            Once = false;
            //延迟1秒调用
            Invoke("RealTimeWeather", 1.0f);
        }
    }

    private void RealTimeWeather()
    {
        //设置时间
        TimeOfDay = float.Parse(DateTime.Now.ToString("HH"));
        if (EnviroManager.instance.Time != null)
        {
            //通过EnviroManager中的Time类修改当前时间的天气
            EnviroManager.instance.Time.SetTimeOfDay(TimeOfDay);
            //根据天气文本修改当前天气类型
            WeatherSwitch(weatherTxt.text);
        }
        Once = true;
    }

    private void WeatherSwitch(string weatherStr)
    {
        switch (weatherStr)
        {
            case "晴":
                EnviroManager.instance.Weather.ChangeWeather(EnviroManager.instance.Weather.Settings.weatherTypes[0]);
                break;
            case "阴":
                EnviroManager.instance.Weather.ChangeWeather(EnviroManager.instance.Weather.Settings.weatherTypes[1]);
                break;
            case "雨":
                EnviroManager.instance.Weather.ChangeWeather(EnviroManager.instance.Weather.Settings.weatherTypes[4]);
                break;
            case "多云":
                EnviroManager.instance.Weather.ChangeWeather(EnviroManager.instance.Weather.Settings.weatherTypes[2]);
                break;
            case "中雨":
                EnviroManager.instance.Weather.ChangeWeather(EnviroManager.instance.Weather.Settings.weatherTypes[4]);
                break;
            case "雪":
                EnviroManager.instance.Weather.ChangeWeather(EnviroManager.instance.Weather.Settings.weatherTypes[5]);
                break;
            case "雾":
                EnviroManager.instance.Weather.ChangeWeather(EnviroManager.instance.Weather.Settings.weatherTypes[3]);
                break;
            default:
                EnviroManager.instance.Weather.ChangeWeather(EnviroManager.instance.Weather.Settings.weatherTypes[0]);
                break;
                
        }
    }
}
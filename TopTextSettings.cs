using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System;
using System.IO;
using UnityEngine.Networking;

//数据类一定要序列化后 才可以进行Json格式解析
[Serializable]
public class JsonTest
{
    public string Name = "Alice";
    public string Age = "18";
    public string City = "Ning Bo";
}

[Serializable]
public class WeatherData
{
    public string status;
    public string count;
    public string info;
    public string infocode;
    public Lives[] lives;
}

[Serializable]
public class Lives
{
    public string province;
    public string city;
    public string adcode;
    public string weather;
    public string temperature;
    public string winddirection;
    public string windpower;
    public string humidity;
    public string reporttime;
    public float temperature_float;
    public float humidity_float;
}

public class TopTextSettings : MonoBehaviour
{
    //TMP
    public TextMeshProUGUI dateText;//日期文本
    public TextMeshProUGUI timeText;//时间文本
    public TextMeshProUGUI weatherText;//天气文本
    public TextMeshProUGUI temperatureText;//温度文本
    public TextMeshProUGUI windText;//风向文本
    //Legacy Text  public Text dateText; using UnityEngine.UI;

    public float weatherUpdateTime = 5.0f;
    public float timer = 0;

    private string url =
        "https://restapi.amap.com/v3/weather/weatherInfo?city=330212&key=d3405773116d610d1ec499d5fbb8fa21&output=json";

    private void Start()
    {
        //JsonTest test = new JsonTest();
        ////转成Json格式 true：友好阅读方式 换行
        //string jsonData = JsonUtility.ToJson(test, true);
        //Debug.Log(jsonData);
        //SaveJsonData(test, "test.json");
        //JsonTest testData = LoadLocalJsonData<JsonTest>("test.json");
        //if (testData != null)
        //{
        //    Debug.Log(testData.Name);
        //}
        //DeleteJsonData("test.json");
        //FetchOnlineJsonData<WeatherData>(url,
        //(jsonData) =>
        //{
        //    //Debug.Log(JsonUtility.ToJson(jsonData, true));
        //    if (jsonData.lives!=null && jsonData.lives.Length>0)
        //    {
        //        //设置天气文本
        //        weatherText.text = jsonData.lives[0].weather + "天";
        //        temperatureText.text = jsonData.lives[0].temperature + "℃";
        //        windText.text = jsonData.lives[0].winddirection + "风" + jsonData.lives[0].windpower + "级";
        //    }
        //},
        //(error) =>
        //{
        //    Debug.LogWarning("网络请求失败: " + error);
        //});
    }

    private void Update()
    {
        //获取当前系统的时间日期 年月日 时分秒
        dateText.text = DateTime.Now.ToString("yyyy-MM-dd");
        timeText.text = DateTime.Now.ToString("HH:mm:ss");
        //开启计时器
        timer += Time.deltaTime;
        if (timer >= weatherUpdateTime)
        {
            timer = 0;//计时器归零
            //获取网络天气数据，更新文本
            FetchOnlineJsonData<WeatherData>(url,
            (jsonData) =>
            {
                //Debug.Log(JsonUtility.ToJson(jsonData, true));
                if (jsonData.lives != null && jsonData.lives.Length > 0)
                {
                    //设置天气文本
                    weatherText.text = jsonData.lives[0].weather;
                    temperatureText.text = jsonData.lives[0].temperature + "摄氏度";
                    windText.text = jsonData.lives[0].winddirection + "风" + jsonData.lives[0].windpower + "级";
                }
            },
            (error) =>
            {
                Debug.LogWarning("网络请求失败: " + error);
            });
        }
    }

    /// <summary>
    /// 将数据保存成Json格式在当前项目文件本地
    /// </summary>
    /// <param name="data">数据</param>
    /// <param name="fileName">文件名</param>
    public void SaveJsonData(object data, string fileName)
    {
        //定义项目相对路径的地址 + 文件名
        string filePath = Path.Combine(Application.persistentDataPath, fileName);
        string jsonData = JsonUtility.ToJson(data, true);
        //写入filePath 文件不存在，写入。文件已存在，覆盖
        File.WriteAllText(filePath, jsonData);
        Debug.Log("文件已写入：" + filePath);
    }

    public void FetchOnlineJsonData<T>(string url, Action<T> onSuccess, Action<string> onError)
    {
        StartCoroutine(FetchOnlineJsonDataCoroutine<T>(url, onSuccess, onError));
    }

    private IEnumerator FetchOnlineJsonDataCoroutine<T>(string url, Action<T> onSuccess, Action<string> onError)
    {
        //发送网络请求
        using UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();
        //网络请求成功有返回
        if (request.result == UnityWebRequest.Result.Success)
        {
            //获取网络请求结果文本
            string webData = request.downloadHandler.text;
            //将结果文本转换成json数据格式
            T jsonData = JsonUtility.FromJson<T>(webData);
            onSuccess?.Invoke(jsonData);
        }
        else
        {
            //网络请求失败没有返回
            onError?.Invoke(request.error);
        }
    }

    public T LoadLocalJsonData<T>(string fileName)
    {
        //获取fileName的本地地址
        string filePath = Path.Combine(Application.persistentDataPath, fileName);
        if (File.Exists(filePath))
        {
            //当前文件存在
            string data = File.ReadAllText(filePath);
            //通过JsonUtility反序列化成T类型的数据结构
            T dataT = JsonUtility.FromJson<T>(data);
            Debug.Log("已成功加载数据");
            return dataT;
        }
        else
        {
            //当前文件不存在
            Debug.LogWarning("文件不存在，无法加载数据" + filePath);
            return default(T);
        }
    }

    public void DeleteJsonData(string fileName)
    {
        //获取fileName的本地地址
        string filePath = Path.Combine(Application.persistentDataPath, fileName);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            Debug.Log(filePath + "文件已删除！");
        }
        else
        {
            Debug.LogWarning("文件不存在,无法删除！" + filePath);
        }
    }
}
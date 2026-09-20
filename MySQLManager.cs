using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MySql.Data.MySqlClient;
using TMPro;
using UnityEngine.UI;

public class MySQLManager : MonoBehaviour
{
    [Header("连接数据库")]
    public string server = "127.0.0.1";
    public string port = "3306";
    public string user = "root";
    public string pwd = "ABCabc123@";
    public string database = "citytwin";

    [Header("人口信息")]
    public TextMeshProUGUI[] populationTexts;

    [Header("财政信息")]
    public TextMeshProUGUI[] financeTexts;
    public TextMeshProUGUI[] ratioTexts;
    public TextMeshProUGUI outText;
    public Slider[] financeSliders;

    [Header("交通信息")]
    public TextMeshProUGUI[] trafficTexts;
    public TextMeshProUGUI busRatioText;
    public TextMeshProUGUI subwayRatioText;
    public Slider efficiencySlider;
    public TextMeshProUGUI efficiencyText;

    [Header("医疗信息")]
    public TextMeshProUGUI[] medicalTexts;
    public Slider[] medicalSliders;
    public TextMeshProUGUI[] medicalRatioTexts;

    [Header("环境信息")]
    public TextMeshProUGUI[] environmentTexts;
    public TextMeshProUGUI envScoreText;
    public TextMeshProUGUI envQualityText;

    //存放数据库查询结果
    private List<string> resultList = new List<string>();
    //更新数据计时器
    private float updateDataTime = 3.0f;
    private float timer = 0;

    private MySQLTools sqlTool = new MySQLTools();

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > updateDataTime)
        {
            timer = 0;
            //查询人口数量
            ExcuteSQL("population", "number");
            DisplayData(populationTexts);

            //查询财政信息
            ExcuteSQL("finance", "itemValue");
            DisplayData(financeTexts);
            SetFinanceInfo();

            //查询交通信息
            ExcuteSQL("traffic", "itemValue");
            DisplayData(trafficTexts);
            SetTrafficInfo();

            //查询医疗信息
            ExcuteSQL("medical", "itemValue");
            DisplayData(medicalTexts);
            SetMedicalInfo();

            //查询环境信息
            ExcuteSQL("environment", "itemValue");
            DisplayData(environmentTexts);
            SetEnvironmentInfo();
        }
    }

    private void DisplayData(TextMeshProUGUI[] texts)
    {
        for (int i = 0; i < texts.Length; i++)
        {
            texts[i].text = resultList[i];
        }
    }

    private void SetFinanceInfo()
    {
        //显示总支出
        float eduOut = float.Parse(financeTexts[1].text);
        float medicOut = float.Parse(financeTexts[2].text);
        float societyOut = float.Parse(financeTexts[3].text);
        float otherOut = float.Parse(financeTexts[4].text);
        float sum = eduOut + medicOut + societyOut + otherOut;
        outText.text = (sum).ToString();
        //设置滑动条显示
        financeSliders[0].value = eduOut / sum;
        financeSliders[1].value = medicOut / sum;
        financeSliders[2].value = societyOut / sum;
        financeSliders[3].value = otherOut / sum;
        //设置百分比文本显示
        ratioTexts[0].text = Mathf.RoundToInt((eduOut / sum) * 100) + "%";
        ratioTexts[1].text = Mathf.RoundToInt((medicOut / sum) * 100) + "%";
        ratioTexts[2].text = Mathf.RoundToInt((societyOut / sum) * 100) + "%";
        ratioTexts[3].text = Mathf.RoundToInt((otherOut / sum) * 100) + "%";
    }

    private void SetTrafficInfo()
    {
        //交通信息:0=公交运行,1=公交总数,2=地铁运行,3=地铁总数,4=运行效率
        float busRunning = float.Parse(trafficTexts[0].text);
        float busTotal = float.Parse(trafficTexts[1].text);
        float subwayRunning = float.Parse(trafficTexts[2].text);
        float subwayTotal = float.Parse(trafficTexts[3].text);
        float efficiency = float.Parse(trafficTexts[4].text);

        //公交/地铁运行比例
        busRatioText.text = Mathf.RoundToInt((busRunning / busTotal) * 100) + "%";
        subwayRatioText.text = Mathf.RoundToInt((subwayRunning / subwayTotal) * 100) + "%";

        //运行效率进度条(0~1)
        efficiencySlider.value = efficiency / 100f;
        efficiencyText.text = efficiency + "%";
    }

    private void SetMedicalInfo()
    {
        //医疗信息:0=公立当前,1=公立最大,2=私立当前,3=私立最大
        float publicCurrent = float.Parse(medicalTexts[0].text);
        float publicMax = float.Parse(medicalTexts[1].text);
        float privateCurrent = float.Parse(medicalTexts[2].text);
        float privateMax = float.Parse(medicalTexts[3].text);

        //承载比例
        medicalSliders[0].value = publicCurrent / publicMax;
        medicalSliders[1].value = privateCurrent / privateMax;

        medicalRatioTexts[0].text = Mathf.RoundToInt((publicCurrent / publicMax) * 100) + "%";
        medicalRatioTexts[1].text = Mathf.RoundToInt((privateCurrent / privateMax) * 100) + "%";
    }

    private void SetEnvironmentInfo()
    {
        //环境信息:0=采集点1,1=采集点2,2=采集点3
        float point1 = float.Parse(environmentTexts[0].text);
        float point2 = float.Parse(environmentTexts[1].text);
        float point3 = float.Parse(environmentTexts[2].text);

        //综合评分取平均值
        float avgScore = (point1 + point2 + point3) / 3f;
        envScoreText.text = Mathf.RoundToInt(avgScore).ToString();

        //根据评分显示质量等级(可以按你的实际标准调整数值区间)
        if (avgScore >= 90)
        {
            envQualityText.text = "优良";
        }
        else if (avgScore >= 70)
        {
            envQualityText.text = "良好";
        }
        else
        {
            envQualityText.text = "较差";
        }
    }

    private void ExcuteSQL(string talbeName, string colName)
    {
        //连接数据库
        if (sqlTool.LinkToMySQL(server, port, user, pwd, database))
        {
            //查询数据
            resultList = sqlTool.SQLSelect(talbeName, colName);

            //关闭数据库
            sqlTool.CloseMySQLConnection();
        }
    }
}
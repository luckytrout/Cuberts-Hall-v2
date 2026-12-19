using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DrawSettingController : MonoBehaviour
{
    public Slider lineWidthSlider;
    public Text lineWidthText;
    public Slider transparencySlider;
    public Text transparencyText;
    public InputField drawColorInputField;
    public TMP_Text InvalidHexText;

    public DrawViewController drawViewController;

    void Start()
    {
        lineWidthSlider.value = drawViewController.GetDrawLineWidth();
        lineWidthSlider.onValueChanged.AddListener(delegate { LineWidthChanged(); });
        transparencySlider.value = drawViewController.GetDrawTransparency();
        transparencySlider.onValueChanged.AddListener(delegate { TransparencyChanged(); });
        //drawColorInputField.text = "#" + ColorUtility.ToHtmlStringRGB(drawViewController.GetDrawColor());
        drawColorInputField.onEndEdit.AddListener(delegate { DrawColorChanged(); });
        InvalidHexText.text = " ";
    }

    void LineWidthChanged()
    {
        lineWidthText.text = lineWidthSlider.value.ToString();
        drawViewController.SetDrawLineWidth((int)lineWidthSlider.value);
    }

    void TransparencyChanged()
    {
        transparencyText.text = transparencySlider.value.ToString();
        drawViewController.SetDrawTransparency(transparencySlider.value);
    }

    void DrawColorChanged()
    {
        Color colorToSet;
        if (ColorUtility.TryParseHtmlString(drawColorInputField.text, out colorToSet))
        {
            InvalidHexText.text = ColorUtility.ToHtmlStringRGB(colorToSet);
            drawViewController.SetDrawColor(colorToSet);
        }
        else
        {
            InvalidHexText.text = "bad input";
            Debug.Log("invalid color input");
        }
    }

    public void ChangeToPresetColorRed()
    {
        drawViewController.SetDrawColor(Color.red);
    }

    public void ChangeToPresetColorGreen()
    {
        drawViewController.SetDrawColor(Color.green);
    }

    public void ChangeToPresetColorBlue()
    {
        drawViewController.SetDrawColor(Color.blue);
    }

    public void ChangeToClear()
    {
        drawViewController.SetDrawColor(Color.clear);
    }
}

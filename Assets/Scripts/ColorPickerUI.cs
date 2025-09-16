using UnityEngine;
using UnityEngine.UI;


public class ColorPickerUI : MonoBehaviour
{
    public static ColorPickerUI Instance { get; private set; }


    [Header("UI Refs")]
    public Slider sliderR;
    public Slider sliderG;
    public Slider sliderB;
    public Image previewImage;
    public Button applyButton;


    WallSelectable target;


    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);


        // set slider ranges
        sliderR.minValue = 0; sliderR.maxValue = 1;
        sliderG.minValue = 0; sliderG.maxValue = 1;
        sliderB.minValue = 0; sliderB.maxValue = 1;


        sliderR.onValueChanged.AddListener(_ => UpdatePreview());
        sliderG.onValueChanged.AddListener(_ => UpdatePreview());
        sliderB.onValueChanged.AddListener(_ => UpdatePreview());


        applyButton.onClick.AddListener(ApplyColor);


        UpdatePreview();
    }


    public void OnSelectionChanged(WallSelectable w) // This function will only preview colors in the image 
    {
        target = w;
        if (target != null)
        {
            sliderR.value = 1;
            sliderG.value = 1;
            sliderB.value = 1;

            UpdatePreview();
        }
       
        
    }


    void UpdatePreview()
    {
        previewImage.color = new Color(sliderR.value, sliderG.value, sliderB.value, 1f);
    }

    public void ApplyColor() // This is main function which will change your wall colors on the basis of the sliders value
    {
        if (target == null) return;
        var col = new Color(sliderR.value, sliderG.value, sliderB.value, 1f);
        target.SetColor(col);
    }


}
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GraphicArray : MonoBehaviour
{
    public Sprite[] graphics;
    public Image imageComponent;
    int currentImage = 0;

    public TMP_Text textBlock;
    public string[] textContent;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void SwapGraphic(int dir)
    {
        if (graphics == null) return;

        currentImage = (int)Mathf.Repeat(currentImage + dir, graphics.Length);

        imageComponent.sprite = graphics[currentImage];

        //Add text to the image
        if (textBlock == null) return;
        if (textContent[currentImage] == null) textContent[currentImage] = "";
        textBlock.text = textContent[currentImage];
    }
}

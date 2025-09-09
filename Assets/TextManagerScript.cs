using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class TextManagerScript : MonoBehaviour
{

    private string text = "This is a test of the system to make an anime game";
    private int currentChar = 0; //index of the current char to print out
    private int charSpeed = 3; //higher is slower text, every charSpeed frames, the text advances one char.
    private int charCount = 0; //count of number of frames since lsat characer output. Once charCount reaches charSpeed, it is reset and new character is printed.
    private string outputStr = "";
    private TMP_Text component;
    // Start is called before the first frame update
    void Start()
    {
        component = GetComponent<TMP_Text>();

    }

    // Update is called once per frame
    void Update()
    {
        if (charCount >= charSpeed)
        {
            if (currentChar < text.Length) {
                charCount = 0;
                outputStr += text[currentChar];
                component.text = outputStr;
                currentChar++;
            }
            else// else stop printing
            {

            }
        }
        else
        {
            charCount++;
        }

     


    }

    public void setText(string txt)
    {
        text = txt;
        currentChar = 0;
        charCount = 0; //can delete not neessary to rseet charcount
    }

    public void hide()
    {
        text = "";
        currentChar = 0;
        charCount = 0;

    }




}

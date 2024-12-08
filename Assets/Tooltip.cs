using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Tooltip : MonoBehaviour
{

    public TextMeshProUGUI headerField;
    public TextMeshProUGUI contentField;
    public GameObject tooltip;


    RectTransform m_RectTransform;



    // Start is called before the first frame update
    void Start()
    {
        m_RectTransform = GetComponent<RectTransform>();
    }
    public void SetText(string content, string header ="")
    {
        if (string.IsNullOrEmpty(header))
        {
            headerField.gameObject.SetActive(false);
            contentField.gameObject.SetActive(false);
            tooltip.gameObject.SetActive(false);

        }
        else
        {
            headerField.gameObject.SetActive(true);
            contentField.gameObject.SetActive(true);
            tooltip.gameObject.SetActive(true);

            headerField.text = header;



            Vector2 position = Input.mousePosition;


            float pivotX = position.x / Screen.width;
            float pivotY = position.y / Screen.height;

            m_RectTransform.pivot = new Vector2(pivotX, pivotY);

            transform.position = position;


        }

        contentField.text = content;
    }


    private void Update()
    {
        //Vector2 position = Input.mousePosition;

        //transform.position = position;
    }
}

using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class HighlightObject : MonoBehaviour
{
    private Color startcolor;
    SpriteRenderer m_SpriteRenderer;

    float myScale = 1.5f;
    float scaleSpeed = 5;


    private SpriteRenderer sprRend;
    private Rigidbody2D rb;


    private IEnumerator fireCoroutine;


    private Vector3 zAxis = new Vector3(0, 0, 1);


    private GameObject clone1;
    private GameObject clone2;

    public GameObject text;



    public GameObject prefabCastle;
    public GameObject UIcastle;

    public City city;


    [SerializeField]
    public GameObject particle;
    public GameObject Textclone;
    public Canvas canvas;


    [Serializable]
    public struct Castle
    {
        public int xxx;
        public bool idk;
        public object castle;
    }

    void Awake()
    {
        //sprRend = gameObject.AddComponent<SpriteRenderer>() as SpriteRenderer;
        //sprRend.drawMode = SpriteDrawMode.Sliced;

        //rb = gameObject.AddComponent<Rigidbody2D>() as Rigidbody2D;
        //rb.bodyType = RigidbodyType2D.Kinematic;


        //EventSystem.current.SetSelectedGameObject(UIcastle);

    }

    void Start()
    {
        m_SpriteRenderer = GetComponent<SpriteRenderer>();

        //castle = GetComponent<Renderer>();


        //gameObject.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("image256x128");
        //gameObject.transform.Translate(0.0f, 0.0f, 0.0f);
    }


    void OnMouseEnter()
    {

        m_SpriteRenderer = GetComponent<SpriteRenderer>();

        startcolor = m_SpriteRenderer.material.color;

        m_SpriteRenderer.material.color = new Color32(255, 255, 200, 255);



        Debug.Log("Hello: " + m_SpriteRenderer.name);

        //m_SpriteRenderer.size += new Vector2(0.05f, 0.01f);
        //sprRend = gameObject.AddComponent<SpriteRenderer>() as SpriteRenderer;

        StartCoroutine(Bigger());
        StopCoroutine(Smaller());
        Debug.Log("1");


        fireCoroutine = Rotating();
        StartCoroutine(fireCoroutine);
        Debug.Log("start");


        //m_SpriteRenderer.transform.localScale = new Vector3(myScale, myScale, myScale);


        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        //Vector3 worldPosition = Input.mousePosition;

        GameObject canvas = GameObject.Find("Canvas");

        Textclone = Instantiate(text, worldPosition, transform.rotation);
        //Textclone.transform.SetParent(Canvas.transform, false);
        //canvas = GetComponent<Canvas>();

        Textclone.transform.SetParent(canvas.transform, false);

        Textclone.transform.position = worldPosition;

    }
    void OnMouseExit()
    {
        m_SpriteRenderer.material.color = startcolor;
        //m_SpriteRenderer.transform.localScale = new Vector3(1, 1, 1);

        StartCoroutine(Smaller());
        StopCoroutine(Bigger());
        Debug.Log("2");


        StopCoroutine(fireCoroutine);
        Debug.Log("stop");


        Destroy(clone1);
        Destroy(clone2);

        //Destroy(Textclone);
    }


    void OnMouseDown()
    {
        // this object was clicked - do something
        Debug.Log("click");

        //city.OnSelect()
        city.SwitchShowHide(true);


        Destroy(clone1);
        Destroy(clone2);


    }



    IEnumerator Bigger()
    {
        float timer = 0;
        while (timer <= 1.0)
        {
            timer += Time.deltaTime * scaleSpeed;
            var newScale = Mathf.Lerp(1, myScale, timer);
            //transform.localScale = new Vector3(newScale, newScale, 1.0);
            m_SpriteRenderer.transform.localScale = new Vector3(newScale, newScale, newScale);
            //Debug.Log(newScale);
            yield return null;

        }
    }


    IEnumerator Smaller()
    {
        float timer = 0;
        while (timer <= 1.0)
        {
            timer += Time.deltaTime * scaleSpeed;
            var newScale = Mathf.Lerp(myScale, 1, timer);
            //transform.localScale = new Vector3(newScale, newScale, 1.0);
            m_SpriteRenderer.transform.localScale = new Vector3(newScale, newScale, newScale);
            //Debug.Log(newScale);
            yield return null;

        }
    }

    IEnumerator Rotating()
    {
        Debug.Log("Rotating");

        //GameObject clone;
        clone1 = Instantiate(particle, m_SpriteRenderer.transform.position + new Vector3(0.8f, -0.5f, 0), transform.rotation);
        clone2 = Instantiate(particle, m_SpriteRenderer.transform.position + new Vector3(0.8f, -0.5f, 0), transform.rotation);



        float stime = 350;
        //float timer = 0;
        while (true)//(timer <= 1.0)
        {
            //timer += Time.deltaTime * scaleSpeed;
            //var newScale = Mathf.Lerp(myScale, 1, timer);
            //transform.localScale = new Vector3(newScale, newScale, 1.0);
            //m_SpriteRenderer.transform.localScale = new Vector3(newScale, newScale, newScale);
            clone1.transform.RotateAround(m_SpriteRenderer.transform.position, zAxis, stime * Time.deltaTime);
            stime -= 0.1f;
            if (stime <= -350)
            {
                stime = 350;
            }

            if (stime <= 300 && stime >= -300)
            {
                clone2.transform.RotateAround(m_SpriteRenderer.transform.position, zAxis, stime * Time.deltaTime);

            }
            //Debug.Log(m_SpriteRenderer.transform.position);
            yield return null;

            //Destroy(clone);

            //Debug.Log(stime);

        }

        //Destroy(clone);

        //Debug.Log("xxx");
    }
}

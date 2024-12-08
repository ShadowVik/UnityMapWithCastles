using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class BackGroundScript : MonoBehaviour, IPointerDownHandler
{

    public City city;

    [SerializeField]
    private GameObject castle;


    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log(name + "Game Object Click in Progress");
        //city.SwitchShowHide(false);

        if (castle.gameObject.activeSelf == true)
        {
            Debug.Log(name + "Game Object Click in Progress xxxxx");
            city.SwitchShowHide(false);
        }
        else
        {
            Debug.Log(name + "Game Object Click in Progress zzzzzzz");
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

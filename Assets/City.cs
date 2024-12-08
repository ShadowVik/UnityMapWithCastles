using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class City : MonoBehaviour, IDeselectHandler, ISelectHandler, IPointerExitHandler
{

    public Image castle;
    public GameObject castleOnMap;

    public GameObject Ncastle;


    EventSystem m_EventSystem;

    private bool state;

    // Start is called before the first frame update
    void Awake()
    {
        //castle = this;
        state = false;
        SwitchShowHide(false);
    }

    private void ChangeState()
    {

    }

    public void OnDeselect(BaseEventData eventData)
    {
        //m_EventSystem.SetSelectedGameObject(castle1);
        Debug.Log("Deselected");
        //isFocused = false;

        //SwitchShowHide();

    }

    public void OnSelect(BaseEventData eventData)
    {
        //m_EventSystem.SetSelectedGameObject(castle1);
        Debug.Log("Selected");
        //isFocused = true;
    }


    public void OnPointerExit(PointerEventData eventData)
    {
        //base.OnPointerExit(eventData);
        //OnDeselect(eventData);
        Debug.Log("qqqqqqqqqqqqqqqqqqqqqqqq");

    }




    public void SwitchShowHide(bool Castlestate)
    {

        //m_EventSystem = EventSystem.current;
        //m_EventSystem.SetSelectedGameObject(Ncastle);
        //state = !state;

        castle.gameObject.SetActive(Castlestate);
        //state = !state;

        Debug.Log("show/hide");
    }

}

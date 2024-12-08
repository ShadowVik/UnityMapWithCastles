using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ToolTipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    public string content;
    public string header;

    private bool coutdown = false;


    public void OnPointerEnter(PointerEventData eventData)
    {
        coutdown = false;
        StartCoroutine(Delay());
        //TooltipSystem.Show(content, header);
        Debug.Log("xx");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        coutdown = true;
        StopCoroutine(Delay());
        TooltipSystem.Hide();
        Debug.Log("xx2");
    }

    IEnumerator Delay()
    {
        Debug.Log("xx3");

        for (float timer = 1f; timer >= 0; timer -= Time.deltaTime)
        {
            Debug.Log("xx4");
            if (coutdown == true)
            {
                coutdown = false;
                yield break;

            }

            TooltipSystem.Show(content, header);
            Debug.Log("zzzz");

        }
        //yield return new WaitForSeconds(1);
        yield return null;
        Debug.Log("xx5");

    }
}

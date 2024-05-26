using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResponsiveDesign : MonoBehaviour
{
    public CanvasScaler[] screenCanvas;
    public GameObject[] scalableObjects;
    List<float> screenRatio = new List<float> {1.1f, 1.25f, 1.4f, 1.6f, 1.7f, 1.8f, 2f, 2.15f, 2.23f, 2.4f};
    List<float> scalingFactor = new List<float> {0.13f, 0.2f, 0.34f, 0.36f, 0.4f, 0.45f, 0.47f, 0.45f, 0.43f};
    public float variableX;
    bool fitCanvas = false;

    private void OnEnable() {
        //ResponsiveCanvas();
        ResponsiveObjects();
    }

    void ResponsiveCanvas(){
        float ratio = (float)Screen.height / Screen.width;
        // Debug.Log("<color=yellow>"+ ratio + "<color=orange>  "+ Screen.height + "x" + Screen.width);
        for (int k = 0; k < scalingFactor.Count; k++)
        {
            // Debug.Log("<color=white>" + ratio + " - " + screenRatio[k] + " - " + (screenRatio[k+1]+0.01f));
            if (ratio >= screenRatio[k] && ratio <= (screenRatio[k + 1]) + 0.01f)
            {
                // Debug.Log("<color=green>" + k);
                for (int s = 0; s < screenCanvas.Length; s++)
                {
                    screenCanvas[s].matchWidthOrHeight = scalingFactor[k];
                }
                fitCanvas = true;
                break;
            }
        }

        if (fitCanvas == false)
        {
            float allFactor = ratio * variableX;
            // Debug.Log("<color=red>" + allFactor);
            for (int s = 0; s < screenCanvas.Length; s++)
            {
                screenCanvas[s].matchWidthOrHeight = allFactor;
            }
        }
    }

    void ResponsiveObjects(){

    }

}

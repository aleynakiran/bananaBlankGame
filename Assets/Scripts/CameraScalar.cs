using UnityEngine;

public class CameraScalar : MonoBehaviour
{
    public void AdjustCamera(int boardWidth, int boardHeight)
    {
        float xCenter = (boardWidth - 1) / 2.0f;
        float yCenter = (boardHeight - 1) / 2.0f;
        
        transform.position = new Vector3(xCenter, yCenter, -10f);

        Camera cam = GetComponent<Camera>();
        float padding = 0.5f;

        float screenRatio = (float)Screen.width / Screen.height;
        float targetRatio = (float)boardWidth / boardHeight;

        if (screenRatio >= targetRatio)
        {
            cam.orthographicSize = (boardHeight / 2.0f) + padding;
        }
        else
        {
            float differenceInSize = targetRatio / screenRatio;
            cam.orthographicSize = ((boardHeight / 2.0f) + padding) * differenceInSize;
        }
    }
}

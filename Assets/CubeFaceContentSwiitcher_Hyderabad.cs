using UnityEngine;

public class SimpleCubeFaceSwitcher_2 : MonoBehaviour
{
    [Header("Face Content GameObjects")]
    public GameObject face1Content; // Front
    public GameObject face2Content; // Back
    public GameObject face3Content; // Right
    public GameObject face4Content; // Left
    public GameObject face5Content; // Top

    [Header("Settings")]
    public Camera arCamera; // Drag your ARCamera here in Inspector
    public float switchThreshold = 0.1f; // Prevents flickering

    private int currentFace = -1;

    void Start()
    {
        // Try to find AR Camera if not assigned
        if (arCamera == null)
        {
            arCamera = Camera.main;
            if (arCamera == null)
            {
                Debug.LogError("SimpleCubeFaceSwitcher: No camera found!");
            }
        }

        HideAll();
    }

    void Update()
    {
        if (arCamera == null) return;

        // Get direction from cube to camera
        Vector3 toCamera = (arCamera.transform.position - transform.position).normalized;

        // Calculate dot products with each face normal
        // For Vuforia MultiTarget, you may need to adjust these based on your cube setup
        float[] dots = new float[6];
        dots[0] = Vector3.Dot(transform.forward, toCamera);   // Front (Face 1)
        dots[1] = Vector3.Dot(-transform.forward, toCamera);  // Back (Face 2)
        dots[2] = Vector3.Dot(transform.right, toCamera);     // Right (Face 3)
        dots[3] = Vector3.Dot(-transform.right, toCamera);    // Left (Face 4)
        dots[4] = Vector3.Dot(transform.up, toCamera);        // Top (Face 5)
        dots[5] = Vector3.Dot(-transform.up, toCamera);       // Bottom (Face 6)

        // Find which face is most visible (highest dot product)
        int bestFace = 0;
        float bestDot = dots[0];

        for (int i = 1; i < 6; i++)
        {
            if (dots[i] > bestDot)
            {
                bestDot = dots[i];
                bestFace = i;
            }
        }

        // Only switch if significantly better (prevents flickering)
        if (bestFace != currentFace && bestDot > switchThreshold)
        {
            currentFace = bestFace;
            HideAll();

            switch (bestFace)
            {
                case 0:
                    Show(face1Content);
                    Debug.Log("Showing Face 1 (Front)");
                    break;
                case 1:
                    Show(face2Content);
                    Debug.Log("Showing Face 2 (Back)");
                    break;
                case 2:
                    Show(face3Content);
                    Debug.Log("Showing Face 3 (Right)");
                    break;
                case 3:
                    Show(face4Content);
                    Debug.Log("Showing Face 4 (Left)");
                    break;
                case 4:
                    Show(face5Content);
                    Debug.Log("Showing Face 5 (Top)");
                    break;
                case 5:
                    // Bottom face - optionally show nothing or a 6th face
                    Debug.Log("Bottom face visible");
                    break;
            }
        }
    }

    void HideAll()
    {
        if (face1Content != null) face1Content.SetActive(false);
        if (face2Content != null) face2Content.SetActive(false);
        if (face3Content != null) face3Content.SetActive(false);
        if (face4Content != null) face4Content.SetActive(false);
        if (face5Content != null) face5Content.SetActive(false);
    }

    void Show(GameObject obj)
    {
        if (obj != null) obj.SetActive(true);
    }
}
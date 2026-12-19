using System.Collections;
using UnityEngine;

public class BlendShapeLoop : MonoBehaviour
{
    SkinnedMeshRenderer skinnedMeshRenderer;
    Mesh skinnedMesh;
    int blendShapeCount;
    int playIndex = 0;
    public float animationSpeed = 1.0f; // Adjust this value to control the speed
    public float blendShapeChangeDelay = 0.5f; // Adjust this value to control the delay between blend shape changes
    private float timer = 0f;
    int startRangeIndex = 0;
    int endRangeIndex = 3;
    bool isAnimating = false;

    // Start is called before the first frame update
    void Start()
    {
        skinnedMeshRenderer = GetComponent<SkinnedMeshRenderer>();
        skinnedMesh = skinnedMeshRenderer.sharedMesh;
        blendShapeCount = skinnedMesh.blendShapeCount;
        InitializeBlendShapes();
        carpetIdle();
    }

    // Initialize all blend shapes to zero weight except the starting blend shape in the range
    void InitializeBlendShapes()
    {
        for (int i = 0; i < blendShapeCount; i++)
        {
            if (i == startRangeIndex)
                skinnedMeshRenderer.SetBlendShapeWeight(i, 100f);
            else
                skinnedMeshRenderer.SetBlendShapeWeight(i, 0f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isAnimating)
        {
            timer += Time.deltaTime;

            if (timer >= blendShapeChangeDelay)
            {
                skinnedMeshRenderer.SetBlendShapeWeight(playIndex, 0f); // Set the current blend shape weight to 0

                playIndex++;
                if (playIndex > endRangeIndex)
                {
                    // Reset to the starting blend shape index for the range
                    //playIndex = endRangeIndex;

                    // Stop animating once the range is completed
                    isAnimating = false;
                }

                skinnedMeshRenderer.SetBlendShapeWeight(playIndex, 100f); // Set the new blend shape weight to 100

                timer = 0f; // Reset the timer
            }
        }
    }

    // Method to start animating a specific range
    public void StartAnimatingRange(int start, int end)
    {
        startRangeIndex = Mathf.Clamp(start, 0, blendShapeCount - 1);
        endRangeIndex = Mathf.Clamp(end, startRangeIndex, blendShapeCount - 1);

        playIndex = startRangeIndex; // Set the initial blend shape index to startRangeIndex
        InitializeBlendShapes();

        isAnimating = true;
    }


    public void carpetIdle()
    {
        StartAnimatingRange(1, 30);
    }

    public void carpet1Open()
    {
        StartAnimatingRange(40, 70);
    }
    public void carpet1Close()
    {
        StartAnimatingRange(80, 120);
    }

    public void carpet2Open()
    {
        StartAnimatingRange(120, 160);
    }

    public void carpet2Close()
    {
        StartAnimatingRange(160, 200);
    }

    public void carpet1n2Open()
    {
        StartAnimatingRange(200, 240);
    }
    public void carpet1n2Close()
    {
        StartAnimatingRange(240, 259);
    }
}

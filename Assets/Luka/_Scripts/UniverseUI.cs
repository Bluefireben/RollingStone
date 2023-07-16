using UnityEngine;
using UnityEngine.UI;
using System;
public class UniverseUI : MonoBehaviour
{
    public RawImage currentUniverseIcon;
    public RawImage nextUniverseIcon;
    public RawImage previousUniverseIcon;

    public RectTransform[] iconPositions;
    public Texture2D[] universeIcons;
        
    private int currentUniverseIndex = 0;       
    private int nextUniverseIndex = 1;      
    private int previousUniverseIndex = 2;

    private Vector3 targetPosition;
    private bool isMoving = false;
    private float movementTime = 0.8f;
    private float movementTimer = 0.0f;
    
    public Material[] materials;
    
    public ChangeBackground interpolateRadius;
    public CircleController circleController;



    

    private void Start()
    {
        UpdateUI();
    }

    public void ChangeUniverse(int newUniverseIndex)
    {
        if (isMoving)
            return;

        currentUniverseIndex = newUniverseIndex;
        nextUniverseIndex = (currentUniverseIndex + 1) % universeIcons.Length;
        previousUniverseIndex = (currentUniverseIndex + universeIcons.Length - 1) % universeIcons.Length;

        targetPosition = iconPositions[currentUniverseIndex].position;
        isMoving = true;

        UpdateUI();
    }
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            RotateTriangleClockwise();
        }
        else if (Input.GetKeyDown(KeyCode.Q))
        {
            RotateTriangleCounterClockwise();
        }

        if (isMoving)
        {
            movementTimer += Time.deltaTime;
            float t = Mathf.Clamp01(movementTimer / movementTime);

            MoveIcon(currentUniverseIcon, targetPosition, t);
            MoveIcon(nextUniverseIcon, iconPositions[nextUniverseIndex].position, t);
            MoveIcon(previousUniverseIcon, iconPositions[previousUniverseIndex].position, t);

            if (t >= 1.0f)
            {
                isMoving = false;
                movementTimer = 0.0f;
            }
        }
    }
    
    

    private void RotateTriangleClockwise()
    {
        if (isMoving)
            return;

        currentUniverseIndex++;
        nextUniverseIndex++;
        previousUniverseIndex++;

        if (currentUniverseIndex >= universeIcons.Length)
            currentUniverseIndex = 0;

        if (nextUniverseIndex >= universeIcons.Length)
            nextUniverseIndex = 0;

        if (previousUniverseIndex >= universeIcons.Length)
            previousUniverseIndex = 0;

        targetPosition = iconPositions[currentUniverseIndex].position;
        isMoving = true;

        Material material;
        Debug.Log("current universe index is: " + currentUniverseIndex);

        switch (currentUniverseIndex)
        {
            //Clouds, Water, Fire
            case 0:
                material = materials[3];
                break;
            case 1:
                material = materials[4];
                break;
            case 2:
                material = materials[5];
                break;
            default:
                material = new Material(Shader.Find("Standard"));
                break;
        }
        
        GameObject.Find("PLAYER").transform.Find("img").GetComponent<Renderer>().material = material;
        interpolateRadius.material = material;

        circleController.StartExpanding();

        interpolateRadius.StartInterpolation();

        UpdateUI();
    }

    private void RotateTriangleCounterClockwise()
    {
        if (isMoving)
            return;

        currentUniverseIndex--;
        nextUniverseIndex--;
        previousUniverseIndex--;

        if (currentUniverseIndex < 0)
            currentUniverseIndex = universeIcons.Length - 1;

        if (nextUniverseIndex < 0)
            nextUniverseIndex = universeIcons.Length - 1;

        if (previousUniverseIndex < 0)
            previousUniverseIndex = universeIcons.Length - 1;

        targetPosition = iconPositions[currentUniverseIndex].position;
        isMoving = true;

        Material material;

        Debug.Log("current universe index is: " + currentUniverseIndex);


        switch (currentUniverseIndex)
        { //Clouds, Water, Fire
            case 0:
                material = materials[0];
                break;
            case 1:
                material = materials[1];
                break;
            case 2:
                material = materials[2];
                break;
            default:
                material = new Material(Shader.Find("Standard"));
                break;
        }
        
        GameObject.Find("PLAYER").transform.Find("img").GetComponent<Renderer>().material = material;
        interpolateRadius.material = material;
        interpolateRadius.StartInterpolation();
        circleController.StartExpanding();

        
        UpdateUI();
    }

    private void MoveIcon(RawImage icon, Vector3 targetPosition, float t)
    {
        icon.rectTransform.position = Vector3.Lerp(icon.rectTransform.position, targetPosition, t);
    }
    
    

    private void UpdateUI()
    {
        currentUniverseIcon.GetComponent<Image>().sprite = Sprite.Create(universeIcons[currentUniverseIndex], new Rect(0, 0, universeIcons[currentUniverseIndex].width, universeIcons[currentUniverseIndex].height), Vector2.one * 0.5f);
        nextUniverseIcon.GetComponent<Image>().sprite = Sprite.Create(universeIcons[nextUniverseIndex], new Rect(0, 0, universeIcons[nextUniverseIndex].width, universeIcons[nextUniverseIndex].height), Vector2.one * 0.5f);
        previousUniverseIcon.GetComponent<Image>().sprite = Sprite.Create(universeIcons[previousUniverseIndex], new Rect(0, 0, universeIcons[previousUniverseIndex].width, universeIcons[previousUniverseIndex].height), Vector2.one * 0.5f);
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        foreach (Transform position in iconPositions)
        {
            Gizmos.DrawSphere(position.position, 10f);
        }
    }
}

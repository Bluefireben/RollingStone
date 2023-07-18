using UnityEngine;
using UnityEngine.UI;
using System;
using TarodevController;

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
    private float movementTime = 1f;
    private float movementTimer = 0.0f;
    
    public Material[] materials;

    public Material backgroundMaterial;
    
    public ChangeBackground interpolateRadius;
    public CircleController circleController;

    Color waterColor;
    Color airColor;
    Color lavaColor;

    private static StateMachine StateMachine;
    private Squiggle _squiggle;

    private void Awake()
    {
        backgroundMaterial = new Material(Shader.Find("Standard"));
        StateMachine = GameObject.Find("StateMachine").GetComponent<StateMachine>();
        _squiggle = GameObject.Find("Main Camera (1)").GetComponentInChildren<Squiggle>();
        waterColor = new Color(96, 177, 178, 0);
        airColor = new Color(206, 150, 190, 0);
        lavaColor = new Color(238, 95, 39, 0);
    }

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


        // if (Input.GetKeyDown(KeyCode.E))
        // {
        //     RotateTriangleClockwise();
        // }
        // else if (Input.GetKeyDown(KeyCode.Q))
        // {
        //     RotateTriangleCounterClockwise();
        // }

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


    public void SwitchUniverse()
    {
        //set color of particle circle material
        Material particleMat = circleController.GetComponentInChildren<ParticleSystemRenderer>().material;
        //particleMat.SetColor();
        
        
        switch ((int)StateMachine.curUniverse.Value)
        {
            //Clouds, Water, Fire
            case 0:
                if (nextUniverseIndex == 0)
                {
                    //cloud to water
                    backgroundMaterial = materials[0];
                    StateMachine.SetUniverse(1);
                    particleMat.SetColor("_Color", waterColor);

                }

                else if (previousUniverseIndex == 0)
                {
                    //cloud to fire
                    backgroundMaterial = materials[3];
                    StateMachine.SetUniverse(2);
                    particleMat.SetColor("_Color", lavaColor);

                }
                else
                {
                    return;

                }

                break;
            case 1:
                if (currentUniverseIndex == 0)
                {
                    //water to cloud
                    backgroundMaterial = materials[5];
                    StateMachine.SetUniverse(0);
                    particleMat.SetColor("_Color", airColor);



                }

                else if (previousUniverseIndex == 0)
                {
                    //water to fire
                    backgroundMaterial = materials[1];
                    StateMachine.SetUniverse(2);
                    particleMat.SetColor("_Color", lavaColor);



                }
                else
                {
                    return;

                }

                break;
            case 2:
                if (currentUniverseIndex == 0)
                {
                    //fire to cloud
                    backgroundMaterial = materials[2];
                    StateMachine.SetUniverse(0);
                    particleMat.SetColor("_Color", airColor);



                }

                else if (nextUniverseIndex == 0)
                {
                    //fire to water
                    backgroundMaterial = materials[4];
                    StateMachine.SetUniverse(1);
                    particleMat.SetColor("_Color", waterColor);

                }
                else
                {
                    return;

                }

                break;
            
            default:
                backgroundMaterial = new Material(Shader.Find("Standard"));
                break;
        }
        
        
        GameObject.Find("Main Camera (1)").transform.Find("img").GetComponent<Renderer>().material = backgroundMaterial;
        interpolateRadius.material = backgroundMaterial;
        _squiggle.material = backgroundMaterial;
        
        circleController.StartExpanding();

        interpolateRadius.isInterpolating = false;
        interpolateRadius.StartInterpolation();
    }
    

    public void RotateTriangleClockwise()
    {
        if (isMoving)
            return;
        
        //save current universe
        //current universe + 1
        //current universe + 1
        // saved current universe AND current universe = chosen material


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


        //set color of particle circle material
        //Material particleMat = circleController.GetComponent<ParticleSystemRenderer>().material;
        //particleMat.SetColor();
        
       //switch ((int)StateMachine.curUniverse.Value)
       //{
       //    //Clouds, Water, Fire
       //    case 0:
       //        material = materials[3];
       //        break;
       //    case 1:
       //        material = materials[4];
       //        break;
       //    case 2:
       //        material = materials[5];
       //        break;
       //    default:
       //        material = new Material(Shader.Find("Standard"));
       //        break;
       //}


       //
       //GameObject.Find("Main Camera (1)").transform.Find("img").GetComponent<Renderer>().material = material;
       //interpolateRadius.material = material;

      

       //circleController.StartExpanding();

       //interpolateRadius.isInterpolating = false;
       //interpolateRadius.StartInterpolation();

        UpdateUI();
    }

    public void RotateTriangleCounterClockwise()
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



       // switch (currentUniverseIndex)
       // { //Clouds, Water, Fire
       //     case 0:
       //         material = materials[0];
       //         break;
       //     case 1:
       //         material = materials[1];
       //         break;
       //     case 2:
       //         material = materials[2];
       //         break;
       //     default:
       //         material = new Material(Shader.Find("Standard"));
       //         break;
       // }
       // 
       // GameObject.Find("Main Camera (1)").transform.Find("img").GetComponent<Renderer>().material = material;
       // interpolateRadius.material = material;
       // 
       // interpolateRadius.isInterpolating = false;
//
       // interpolateRadius.StartInterpolation();
       // circleController.StartExpanding();
//
        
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

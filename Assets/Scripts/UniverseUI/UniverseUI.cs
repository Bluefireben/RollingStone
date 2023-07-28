using UnityEngine;
using UnityEngine.UI;
using System.Collections;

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

    Color waterColor = new Color(0.517f, 220/255.0f, 207/255.0f, 0.5f);
    Color airColor = new Color(250/255.0f, 166/255.0f, 255/255.0f, 0.5f);
    Color lavaColor = new Color(235/255.0f, 130/255.0f, 88/255.0f, 0.5f);

    [SerializeField] private StateMachine StateMachine;
    public Squiggle _squiggle;

    private bool switchable = true;

    private void Awake()
    {
        backgroundMaterial = new Material(Shader.Find("Standard"));
        StateMachine = GameObject.Find("StateMachine").GetComponent<StateMachine>();
        _squiggle = GameObject.Find("Main Camera (1)").GetComponentInChildren<Squiggle>();
    }

    
    public void SwitchUniverse()
    {
        if(!switchable) {
            return;
        }
        //set color of particle circle material
        Material particleMat = circleController.GetComponentInChildren<ParticleSystemRenderer>().material;
        
        switch (StateMachine.GetUniverse())
        {
            //Clouds, Water, Fire
            case Universe.Clouds:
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
            case Universe.Water:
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
            case Universe.Fire:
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
        //_squiggle.material = backgroundMaterial;
        
        circleController.StartExpanding();

        interpolateRadius.StartInterpolation();
        StartCoroutine(SwitchingBlock());
    }

    private IEnumerator SwitchingBlock() {
        switchable = false;
        yield return new WaitForSeconds(1.5f);
        switchable = true;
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

        isMoving = true;
        StartCoroutine(MoveIcons());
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

        isMoving = true;
        StartCoroutine(MoveIcons());
    }

    IEnumerator MoveIcons() {
        float t = 0;
        while (isMoving)
        {
            movementTimer += Time.deltaTime;
            t = Mathf.Clamp01(movementTimer / movementTime);

            MoveIcon(currentUniverseIcon, iconPositions[currentUniverseIndex].position, t);
            MoveIcon(nextUniverseIcon, iconPositions[nextUniverseIndex].position, t);
            MoveIcon(previousUniverseIcon, iconPositions[previousUniverseIndex].position, t);

            if (t >= 1.0f)
            {
                isMoving = false;
                movementTimer = 0.0f;
            }

            yield return null;
        }  
    }

    private void MoveIcon(RawImage icon, Vector3 targetPosition, float t)
    {
        icon.rectTransform.position = Vector3.Lerp(icon.rectTransform.position, targetPosition, t);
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

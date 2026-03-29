using System.Collections.Generic;
using Unity.MLAgents;
using UnityEngine;

public class SoccerBallController : MonoBehaviour
{


    public GameObject area;
    [HideInInspector] public SoccerEnvController envController;
    public string purpleGoalTag = "purpleGoal";
    public string blueGoalTag = "blueGoal";


    private void Start()
    {
        
        
        envController = area.GetComponent<SoccerEnvController>();
        
    }

    public void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag(purpleGoalTag))
        {
            envController.GoalTouched(Team.Blue);
        }

        if (col.gameObject.CompareTag(blueGoalTag))
        {
            envController.GoalTouched(Team.Purple);
        }
    }
    
}

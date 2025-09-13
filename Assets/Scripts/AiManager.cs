using System.Collections.Generic;
using UnityEngine;

public class AiManager : MonoBehaviour
{

    public List<Transform> waypoints; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    void FollowPath()
    {
        for (int i = 0; i < waypoints.Count; i++)
        {
            // Logic to move AI towards each waypoint
            Transform waypoint = waypoints[i];
            if (waypoint != null) { 
            
            
            }

            // Move AI towards the waypoint
            // This is a placeholder for actual movement logic
            Debug.Log("Moving towards waypoint: " + waypoint.position);
        }
    }

    void MovetowardsPosition()
    {

    }
}

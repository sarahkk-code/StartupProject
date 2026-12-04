using UnityEngine;
using UnityEngine.AI;

public class Leader : MonoBehaviour
{
    GameObject[] teamMembers;
    int nbTeamMembers, nbTargets;

    // used only by the leader of the opposite team (teamLeader)
    Animator anim;
    AnimatorStateInfo info;
    GameObject[] wayPoints;
    int wpIndex;
    bool attackLaunched;

    void Start()
    {
        if (gameObject.name == "teamLeader") teamMembers = GameObject.FindGameObjectsWithTag("team2");
        else teamMembers = GameObject.FindGameObjectsWithTag("teamMember");
        nbTeamMembers = teamMembers.Length;

        if (gameObject.name == "teamLeader")
        {
            anim = gameObject.GetComponent<Animator>();
            wayPoints = new GameObject[4];
            for (int i = 0; i < 4; i++)
            {
                wayPoints[i] = GameObject.Find("WP" + i);
            }
            wpIndex = 0;
            anim.SetTrigger("startPatrolling");
        }
    }

    void Update()
    {
        if (gameObject.name == "teamLeader")
        {
            patrol();
            detectTargets();
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.P))
            {
                attack();
            }
            if (Input.GetKeyDown(KeyCode.O))
            {
                retreat();
            }
        }
    }

    void patrol()
    {
        info = anim.GetCurrentAnimatorStateInfo(0);
        if (info.IsName("patrol"))
        {
            GameObject wp = wayPoints[wpIndex];
            GetComponent<NavMeshAgent>().SetDestination(wp.transform.position);
            GetComponent<NavMeshAgent>().isStopped = false;
            if (Vector3.Distance(wp.transform.position, gameObject.transform.position) < 2.0f)
            {
                wpIndex++;
                if (wpIndex >= wayPoints.Length) wpIndex = 0;
            }
        }
    }

    // the leader launches an attack when a member of the other team is within 10 meters
    void detectTargets()
    {
        bool targetNearby = false;
        GameObject[] opponents = GameObject.FindGameObjectsWithTag("teamMember");
        for (int i = 0; i < opponents.Length; i++)
        {
            if (Vector3.Distance(opponents[i].transform.position, gameObject.transform.position) < 10.0f)
                targetNearby = true;
        }
        if (targetNearby && !attackLaunched) attack();
        attackLaunched = targetNearby;
    }

    public void attack()
    {
        //GameObject[] allTargets = GameObject.FindGameObjectsWithTag ("target");
        GameObject[] allTargets;
        if (gameObject.name == "teamLeader") allTargets = GameObject.FindGameObjectsWithTag("teamMember");
        else allTargets = GameObject.FindGameObjectsWithTag("team2");

        nbTargets = allTargets.Length;
        if (nbTargets == 0) return;

        for (int i = 0; i < nbTeamMembers; i++)
        {
            if (teamMembers[i] != null)
                teamMembers[i].GetComponent<TeamMember>().attack(allTargets[i % nbTargets]);
        }
    }

    void retreat()
    {
        for (int i = 0; i < nbTeamMembers; i++)
        {
            if (teamMembers[i] != null)
                teamMembers[i].GetComponent<TeamMember>().retreat();
        }
    }
}

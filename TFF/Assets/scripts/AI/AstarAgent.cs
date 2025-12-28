using UnityEngine;
using System.Collections.Generic;

public class AstarAgent : MonoBehaviour
{
    public AstarAlgorythm grid;
    public Transform target;
    public float speed = 3f;

    List<Node> path;
    int index;

    void Start()
    {
        path = AStar.FindPath(grid, transform.position, target.position);
    }

    void Update()
    {
        if (path == null || index >= path.Count) return;

        Vector2 targetPos = path[index].pos;
        transform.position = Vector2.MoveTowards(
            transform.position, targetPos, speed * Time.deltaTime);

        if ((Vector2)transform.position == targetPos)
            index++;
    }

    void OnDrawGizmos()
    {
        if (path == null) return;

        Gizmos.color = Color.blue;
        for (int i = 0; i < path.Count - 1; i++)
            Gizmos.DrawLine(path[i].pos, path[i + 1].pos);
    }
}
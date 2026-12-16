using System.Collections.Generic;
using Unity.VectorGraphics;
using UnityEngine;

public class PlayerGoapAgent : MonoBehaviour
{
    public Transform target;
    public PlayerPathfinding mover;
    public PlayerSound playerSound; // Assign your PlayerSound component here

    [Header("Sight & Light")]
    public VisionSensor vision;
    public Transform blindGuard;

    [Header("Footstep Sound Settings")]
    public float stepInterval = 0.5f;
    private float stepTimer;
    private float currentNoiseRange;
    private Vector3 lastRequestedTargetPos;
    private bool hasRequestedInitialPath;

    public float turnSpeed = 10f;
    private Vector3 previousPosition;

    private HashSet<int> guardsLightingPlayer = new HashSet<int>();
    public bool litByDeafGuard => guardsLightingPlayer.Count > 0;

    private GoapPlanner planner = new GoapPlanner();
    private List<GoapAction> actions = new List<GoapAction>();
    private Dictionary<string, bool> worldState = new Dictionary<string, bool>();
    private Dictionary<string, bool> goal = new Dictionary<string, bool> { { "escaped", true } };

    private void Start()
    {
        previousPosition = transform.position;
    }


    private void Awake()
    {
        // Note: Hearing.cs uses hearingRange = 4f and checks: (soundRange + hearingRange) >= distance
        // Crouch (0.2f) -> heard within 4.2m
        actions.Add(
            new GoapAction("CrouchToExit", cost: 2f, moveSpeed: 2f, noiseRange: 0.2f)
                .WithPrecondition("seesBlindGuard", true)
                .WithEffect("escaped", true)
        );

        // Run (5f) -> heard within 9.0m
        actions.Add(
            new GoapAction("RunToExit", cost: 1f, moveSpeed: 7f, noiseRange: 5f)
                .WithPrecondition("litByDeafGuard", true)
                .WithPrecondition("seesBlindGuard", false)
                .WithEffect("escaped", true)
        );

        // Walk (1.5f) -> heard within 5.5m
        actions.Add(
            new GoapAction("WalkToExit", cost: 3f, moveSpeed: 4f, noiseRange: 1.5f)
                .WithPrecondition("seesBlindGuard", false)
                .WithEffect("escaped", true)
        );
    }

    private void Update()
    {
        if (target == null || mover == null) return;

        worldState["seesBlindGuard"] = vision != null && vision.CanSee(blindGuard);
        worldState["litByDeafGuard"] = litByDeafGuard;
        worldState["escaped"] = Vector3.Distance(transform.position, target.position) < 0.6f;

        Queue<GoapAction> plan = planner.Plan(worldState, actions, goal);
        if (plan != null && plan.Count > 0)
        {
            GoapAction currentAction = plan.Peek();
            SetMovement(currentAction.moveSpeed, currentAction.noiseRange);
            mover.RequestPath(target.position);
        }
        if (!hasRequestedInitialPath || Vector3.Distance(lastRequestedTargetPos, target.position) > 0.25f)
        {
            mover.target = target;
            mover.RequestPath(target.position);
            lastRequestedTargetPos = target.position;
            hasRequestedInitialPath = true;
        }

        FaceMovementDirection();
        previousPosition = transform.position;

        EmitFootstepSound();
    }

    private void FaceMovementDirection()
    {
        Vector3 moveDelta = transform.position - previousPosition;
        moveDelta.y = 0f; // Keep rotation horizontal so the player doesn't tilt up/down

        if (moveDelta.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDelta.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }
    }

    private void EmitFootstepSound()
    {
        if (playerSound == null) return;

        // Only emit sound while not yet at the exit
        if (worldState.TryGetValue("escaped", out bool escaped) && escaped) return;

        stepTimer -= Time.deltaTime;
        if (stepTimer <= 0f)
        {
            playerSound.PlaySound(transform.position, currentNoiseRange);
            stepTimer = stepInterval;
        }
    }

    public void SetLitByDeafGuard(int guardId, bool lit)
    {
        if (lit) guardsLightingPlayer.Add(guardId);
        else guardsLightingPlayer.Remove(guardId);
    }

    private void SetMovement(float speed, float noise)
    {
        mover.moveSpeed = speed;
        currentNoiseRange = noise;
    }
}
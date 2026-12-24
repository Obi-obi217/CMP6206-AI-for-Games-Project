using System.Collections.Generic;
using UnityEngine;

public class PlayerGoapAgent : MonoBehaviour
{
    public Transform target;
    public PlayerPathfinding mover;
    public PlayerSound playerSound;

    [Header("Sight & Guards")]
    public VisionSensor vision;
    public Deaf[] deafGuards;

    [Header("Retreat")]
    public float retreatDuration = 5f;
    private float retreatTimer;
    private bool isRetreating;

    [Header("Footstep Sound Settings")]
    public float stepInterval = 0.5f;
    private float stepTimer;
    private float currentNoiseRange;

    public bool litByDeafGuard => AnyDeafGuardSeesPlayer();

    private GoapPlanner planner = new GoapPlanner();
    private List<GoapAction> actions = new List<GoapAction>();
    private Dictionary<string, bool> worldState = new Dictionary<string, bool>();
    private Dictionary<string, bool> goal = new Dictionary<string, bool> { { "escaped", true } };
    public bool isCaught { get; private set; }

    private void Awake()
    {
        if (mover == null)
            mover = GetComponent<PlayerPathfinding>();

        if (playerSound == null)
            playerSound = FindFirstObjectByType<PlayerSound>();

        if (vision == null)
            vision = GetComponent<VisionSensor>();

        if (deafGuards == null || deafGuards.Length == 0)
            deafGuards = FindObjectsByType<Deaf>(FindObjectsSortMode.None);

        actions.Add(
            new GoapAction("RetreatFromBlindGuard", cost: 1f, moveSpeed: 3f, noiseRange: 0.5f)
                .WithPrecondition("seesBlindGuard", true)
                .WithPrecondition("retreating", false)
                .WithEffect("escaped", true)
        );

        actions.Add(
            new GoapAction("RunToExit", cost: 1.5f, moveSpeed: 7f, noiseRange: 5f)
                .WithPrecondition("litByDeafGuard", true)
                .WithPrecondition("seesBlindGuard", false)
                .WithEffect("escaped", true)
        );

        actions.Add(
            new GoapAction("WalkToExit", cost: 3f, moveSpeed: 4f, noiseRange: 1.5f)
                .WithPrecondition("seesBlindGuard", false)
                .WithEffect("escaped", true)
        );
    }

    private void Update()
    {
        if (target == null || mover == null) return;

        bool seesBlind = CanSeeAnyBlindGuard();
        bool escaped = Vector3.Distance(transform.position, target.position) <= mover.reachDistance;

        if (isRetreating)
        {
            retreatTimer -= Time.deltaTime;
            if (retreatTimer <= 0f)
            {
                isRetreating = false;
                mover.ResumeExit();
            }
        }
        else if (seesBlind)
        {
            isRetreating = true;
            retreatTimer = retreatDuration;
            mover.Retreat();
        }

        worldState["seesBlindGuard"] = seesBlind;
        worldState["litByDeafGuard"] = litByDeafGuard;
        worldState["retreating"] = isRetreating;
        worldState["escaped"] = escaped;

        if (!escaped)
        {
            mover.SetCanMove(true);
            if (!isRetreating)
                UpdatePathToTarget();

            ApplyChosenAction();
            EmitFootstepSound();
        }
        else
        {
            currentNoiseRange = 0f;
            mover.StopMovement();
        }
    }

    private bool CanSeeAnyBlindGuard()
    {
        return vision != null && vision.CanSeeBlindGuard();
    }

    private bool AnyDeafGuardSeesPlayer()
    {
        if (deafGuards == null) return false;

        for (int i = 0; i < deafGuards.Length; i++)
        {
            if (deafGuards[i] != null && deafGuards[i].CanSeePlayer)
                return true;
        }

        return false;
    }

    private void UpdatePathToTarget()
    {
        if (mover.exitTarget != target)
        {
            mover.exitTarget = target;
            mover.GoToTarget(target);
        }
    }

    private void ApplyChosenAction()
    {
        if (isRetreating)
        {
            mover.moveSpeed = 3f;
            currentNoiseRange = 0.5f;
            return;
        }

        Queue<GoapAction> plan = planner.Plan(worldState, actions, goal);
        if (plan != null && plan.Count > 0)
        {
            GoapAction chosen = plan.Peek();
            mover.moveSpeed = chosen.moveSpeed;
            currentNoiseRange = chosen.noiseRange;
        }
        else
        {
            mover.moveSpeed = 4f;
            currentNoiseRange = 1.5f;
        }
    }

    private void EmitFootstepSound()
    {
        if (playerSound == null) return;

        stepTimer -= Time.deltaTime;
        if (stepTimer <= 0f && mover.moveSpeed != 0)
        {
            playerSound.PlaySound(transform.position, currentNoiseRange);
            stepTimer = stepInterval;
        }
    }

    public void FailRun(string reason = "Caught by blind guard")
    {
        if (isCaught) return;
        isCaught = true;

        currentNoiseRange = 0f;
        mover.StopMovement();
        enabled = false;
        mover.enabled = false;

        Debug.Log($"Run failed: {reason}");
    }

    private void OnDrawGizmos()
    {
        float radius = Application.isPlaying ? currentNoiseRange : 1.5f;
        if (radius <= 0f) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
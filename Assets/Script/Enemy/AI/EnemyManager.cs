using UnityEngine;
using UnityEngine.AI;

public class EnemyManager : CharacterManager
{
    //component
    EnemyLocomotionManager enemyLocomotionManager;
    EnemyAnimatorManager enemyAnimatorManager;
    EnemyStats enemyStats;
    public DeadState deadstate;

    public Rigidbody enemyRigidBody;
    public NavMeshAgent navmeshAgent;

    public State currentState;
    public CharacterStats currentTarget;

    //use to trigger
    public bool isPerformingAction;
    public bool isInteracting;

    //purse value
    public float distanceFromTarget;
    public float rotationSpeed = 25;
    public float maximumAttackRange = 1.5f;

    [Header("A.I Settings")]
    public float detectionRadius = 20;
    //The higher and lower respectively these angles
    public float minimumDetectionAngle = -50;
    public float maximumDetectionAngle = 50;

    //the enemy atk cd
    public float currentRecoveryTime = 0;

    private void Awake()
    {
        enemyLocomotionManager = GetComponent<EnemyLocomotionManager>();
        enemyAnimatorManager = GetComponentInChildren<EnemyAnimatorManager>();
        enemyStats = GetComponent<EnemyStats>();
        navmeshAgent = GetComponent<NavMeshAgent>();
        enemyRigidBody = GetComponent<Rigidbody>();

        navmeshAgent.enabled = true;
        navmeshAgent.updatePosition = false;
        navmeshAgent.updateRotation = false;
        navmeshAgent.isStopped = false;

        enemyRigidBody.isKinematic = true;
        enemyRigidBody.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void Start()
    {
        enemyRigidBody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
    }

    private void Update()
    {
        HandleTargetState();

        HandleRecoveryTimer();

        HandleStateMachine();

    }

    private void LateUpdate()
    {
        if (enemyStats.isDead) return;

        // if not using rootMotionCuse NavMesh to move
        if (!isInteracting)
        {
            Vector3 nextPos = navmeshAgent.nextPosition;
            transform.position = nextPos;
        }
    }

    private void HandleStateMachine()
    {
        if (enemyStats.isDead)
        {
            if (navmeshAgent.enabled)
                navmeshAgent.enabled = false;

            return;
        }

        if (currentState != null)
        {
            State nextState = currentState.Tick(this, enemyStats, enemyAnimatorManager);

            if(nextState != null)
            {
                SwitchToNextState(nextState);
            }
        }
    }

    private void SwitchToNextState(State state)
    {
        currentState = state;
    }

    private void HandleRecoveryTimer()
    {
        if(currentRecoveryTime > 0)
        {
            currentRecoveryTime -= Time.deltaTime;
        }
        if (isPerformingAction && currentRecoveryTime <= 0)
        {
            isPerformingAction = false;
            navmeshAgent.isStopped = false;
        }
    }

    private void HandleTargetState()
    {
        if (currentTarget == null) return;

        //check target is dead, curret Targert reset
        if (currentTarget.isDead)
        {
            currentTarget = null;
            currentState = GetComponent<IdleState>();
            navmeshAgent.ResetPath();
        }
    }
}



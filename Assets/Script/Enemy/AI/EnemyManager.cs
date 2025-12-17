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
    public float rotationSpeed = 80;
    public float maximumAttackRange = 1.5f;

    Vector3 lastPosition;
    public float movementSpeed;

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

        Vector3 currentPos = transform.position;

        // if not using rootMotionCuse NavMesh to move
        if (!isInteracting && navmeshAgent.enabled && navmeshAgent.isOnNavMesh)
        {
            transform.position = navmeshAgent.nextPosition;
        }

        movementSpeed = ((transform.position - currentPos).magnitude) / Time.deltaTime;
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
        if (currentRecoveryTime > 0)
        {
            currentRecoveryTime -= Time.deltaTime;
            return;
        }

        if (isPerformingAction)
        {
            isPerformingAction = false;

            if (navmeshAgent != null &&
                navmeshAgent.enabled &&
                navmeshAgent.isOnNavMesh)
            {
                navmeshAgent.isStopped = false;
            }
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

    public void ResumeNavMeshAgent()
    {
        if (navmeshAgent == null) return;
        if (!navmeshAgent.enabled) return;
        if (!navmeshAgent.isOnNavMesh) return;

        navmeshAgent.Warp(transform.position);
        navmeshAgent.isStopped = false;
    }
}



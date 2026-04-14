using System.Collections;
using Normal.Realtime;
using UnityEngine;

public class RealtimeMagnetBallDispenser : MonoBehaviour
    {
        [SerializeField] private GameObject ballPrefab;
        [SerializeField] private int maxBalls;
        [SerializeField] private int maxBallsPerUser;
        [SerializeField] private int minBalls;
        [SerializeField] private float spawnDuration = 0.5f;
        [SerializeField] private RealtimeDispenserNet realtimeDispenser;
        [SerializeField] private Realtime realtime;

        private void Awake()
        {
            realtime.didConnectToRoom += DidConnectToRoom;
        }

        private Realtime connectedRealtime;
        private void DidConnectToRoom(Realtime realtime1)
        {
            connectedRealtime = realtime1;
            StartCoroutine(MaintainMinBallCount());
        }

        
        private void OnDisable()
        {
            StopAllCoroutines();
            realtimeDispenser.SetModelRemoveAndDestroyAllOwned();
        }

        public void SpawnBall() => SpawnBall(null, null);
        
        public void SpawnBall(Vector3? position = null, Quaternion? rotation = null)
        {
            if (!realtimeDispenser.IsReady) return;
            if (realtimeDispenser.DispensedViewsCount >= maxBalls) return;
            
            if (maxBallsPerUser > 0 && realtimeDispenser.DispensedViewsByUserCount >= maxBallsPerUser)
            {
                realtimeDispenser.SetModelRemoveOneUserDispensedView();
            }

            var ball = Realtime.Instantiate(ballPrefab.name, position ?? transform.position,
                rotation ?? transform.rotation, new Realtime.InstantiateOptions()
                {
                    destroyWhenLastClientLeaves = true,
                    useInstance = connectedRealtime,
                });
            
            var rv = ball.GetComponent<RealtimeView>();
            realtimeDispenser.SetModelAddDispensedView(rv);
            rv.RequestOwnershipOfSelfAndChildren();
            
            if (realtimeDispenser.DispensedViewsCount > maxBalls)
            {
                Debug.LogWarning("Too many balls dispensed. Destroying this one.");
                realtimeDispenser.SetModelRemoveDispensedView(rv);
                return;
            }
        }


        private IEnumerator MaintainMinBallCount()
        {
            while (true)
            {
                if (realtimeDispenser.DispensedViewsCount < minBalls)
                    SpawnBall();
                
                yield return new WaitForSeconds(spawnDuration);
            }
        }
    }
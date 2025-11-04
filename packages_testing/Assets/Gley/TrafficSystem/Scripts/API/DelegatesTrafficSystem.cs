using System.Collections.Generic;
using UnityEngine;
#if GLEY_TRAFFIC_SYSTEM
using TrafficManager = Gley.TrafficSystem.Internal.TrafficManager;
#endif


namespace Gley.TrafficSystem
{
    public delegate void TrafficLightsBehaviour(TrafficLightsColor currentRoadColor, GameObject[] redLightObjects, GameObject[] yellowLightObjects, GameObject[] greenLightObjects, string name);

    public delegate int SpawnWaypointSelector(List<Vector2Int> neighbors, Vector3 position, Vector3 direction, VehicleTypes vehicleType, bool useWaypointPriority);

    public delegate void ModifyTriggerSize(float currentSpeed, BoxCollider frontCollider, float maxSpeed, float minTriggerLength, float maxTriggerLength);

    public class Delegates
    {
        /// <summary>
        /// Controls the dimension of the front trigger based on the vehicle's speed.
        /// </summary>
        /// <param name="modifyTriggerSizeDelegate">new delegate method</param>
        /// <param name="vehicleIndex">vehicle index to apply (-1 apply to all)</param>
        public static void SetModifyTriggerSize(ModifyTriggerSize modifyTriggerSizeDelegate, int vehicleIndex = -1)
        {
#if GLEY_TRAFFIC_SYSTEM
            TrafficManager.Instance.AllVehiclesData?.ModifyTriggerSize(vehicleIndex, modifyTriggerSizeDelegate);
#endif
        }


        /// <summary>
        /// Controls the selection of a free waypoint to instantiate a new vehicle on.
        /// </summary>
        /// <param name="spawnWaypointSelectorDelegate">new delegate method</param>
        public static void SetSpawnWaypointSelector(SpawnWaypointSelector spawnWaypointSelectorDelegate)
        {
#if GLEY_TRAFFIC_SYSTEM
            TrafficManager.Instance.WaypointSelector?.SetSpawnWaypointSelector(spawnWaypointSelectorDelegate);
#endif
        }


        /// <summary>
        /// Controls the behavior of the lights inside a traffic light intersection.
        /// </summary>
        /// <param name="trafficLightsBehaviourDelegate">new delegate method</param>
        public static void SetTrafficLightsBehaviour(TrafficLightsBehaviour trafficLightsBehaviourDelegate)
        {
#if GLEY_TRAFFIC_SYSTEM
            TrafficManager.Instance.IntersectionManager?.SetTrafficLightsBehaviour(trafficLightsBehaviourDelegate);
#endif
        }
    }
}
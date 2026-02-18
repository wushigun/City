using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

public class SimulatorAuthoring : MonoBehaviour
{
    public float velocity;

    class SimulatorAuthoringBaker : Baker<SimulatorAuthoring>
    {
        public override void Bake(SimulatorAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            var buf = AddBuffer<FamilyData>(entity);
            buf.Add(new FamilyData
            {
                peopleAmount = 1,
                lifeLevel = 20
            });
            Entity entity1 = GetEntity(TransformUsageFlags.Dynamic);
            var buf1 = AddBuffer<FactoryData>(entity1);
            buf1.Add(new FactoryData
            {
                effectivity = 1,
                wage = 1,
                inputPrice = 1
            });
            Entity entity2 = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity2, new SimulatorConfig
            {
                velocity = authoring.velocity
            });
        }
    }
}

public struct FamilyData : IBufferElementData
{
    public int peopleAmount;
    public float lifeLevel;
    public float receive;
}

public struct FactoryData : IBufferElementData
{
    public float effectivity;
    public float wage;
    public float inputPrice;
}

public struct SimulatorConfig : IComponentData
{
    public float velocity;
}
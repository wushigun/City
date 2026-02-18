using System.Collections;
using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Transforms;
using UnityEngine;

public partial struct FamilySystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<FamilyData>();
        price = 5;
    }

    public float price;

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {//goods

        float velocity = SystemAPI.GetSingleton<SimulatorConfig>().velocity;

        NativeArray<float> resultValues = new NativeArray<float>(1, Allocator.TempJob);
        var fbuf = SystemAPI.GetSingletonBuffer<FamilyData>();
        var farray = fbuf.AsNativeArray();
        float M = Mathf.Pow(price, 1) * Mathf.Pow(10, 5) / Mathf.Pow(1, 1) / Mathf.Pow(5, 5);
        float a = 5 + 1;
        M = Mathf.Pow(M, 1 / a);
        DemendComputeJob job = new DemendComputeJob
        {
            values = farray,
            M = M,
            ePofIa = Mathf.Exp(1 / a),
            Result = resultValues,
            price = price
        };
        job.ScheduleParallel(farray.Length, 64, state.Dependency).Complete();
        float demend = resultValues[0];

        var sbuf = SystemAPI.GetSingletonBuffer<FactoryData>();
        var sarray = sbuf.AsNativeArray();
        SupplyComputeJob job1 = new SupplyComputeJob
        {
            values = sarray,
            Result = resultValues,
            price = price
        };
        job1.ScheduleParallel(sarray.Length, 64, state.Dependency).Complete();
        float supply = resultValues[0];

        price += (demend - supply) * velocity * SystemAPI.Time.DeltaTime;

        FixedString512Bytes s = default;
        s.Append(price);
        Debug.Log(s);
        resultValues.Dispose();
    }

    public partial struct DemendComputeJob : IJobParallelForBatch
    {//each family
        [ReadOnly]
        public float price;
        [ReadOnly]
        public float M;
        [ReadOnly]
        public float ePofIa; // e powered of inverse a
        [ReadOnly]
        public NativeArray<FamilyData> values;
        public NativeArray<float> Result;
        public void Execute(int startIndex,int count)
        {
            for (int i = startIndex; i < startIndex + count; i++)
            {
                Result[0] += M * Mathf.Pow(ePofIa, values[i].lifeLevel) * 1 / 10 - 1;
            }
        }
    }
    public partial struct SupplyComputeJob : IJobParallelForBatch
    {//each factory
        [ReadOnly]
        public float price;
        public NativeArray<FactoryData> values;
        public NativeArray<float> Result;
        public void Execute(int startIndex, int count)
        {
            for (int i = startIndex; i < startIndex + count; i++)
            {
                Result[0] += values[i].effectivity * Mathf.Log(values[i].effectivity * (price -
                    values[i].inputPrice) / values[i].wage);
            }
        }
    }
    //p1=5 p2=10 a=20 a1=1 a2=5
}

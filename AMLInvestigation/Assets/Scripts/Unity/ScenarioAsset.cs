using AmlTrainer.Core;
using UnityEngine;

namespace AmlTrainer.Unity
{
    [CreateAssetMenu(menuName="AML/Scenario",fileName="Scenario")]
    public sealed class ScenarioAsset : ScriptableObject
    {
        public ScenarioDefinition Definition;
        // A deep copy prevents runtime selections or future editors mutating the asset.
        public ScenarioDefinition CreateRuntimeCopy()=>JsonUtility.FromJson<ScenarioDefinition>(JsonUtility.ToJson(Definition));
    }
}

using UnityEngine;
using EcoGame.Garden.Domain.Entities;

namespace EcoGame.Garden.Infrastructure.Data
{
    /// <summary>
    /// Wrapper for PlantDefinition as a ScriptableObject to allow configuration via Unity Inspector.
    /// Acts as a data source in the Infrastructure layer.
    /// </summary>
    [CreateAssetMenu(fileName = "NewPlantData", menuName = "EcoGame/Garden/Plant Data")]
    public class PlantDataSO : ScriptableObject
    {
        [SerializeField] private PlantDefinition _definition;

        public PlantDefinition Definition => _definition;

        /// <summary>
        /// Overwrites static data with updated balancing values from the Server.
        /// </summary>
        public void OverwriteFromServer(PlantDefinition serverData)
        {
            if (_definition == null) _definition = new PlantDefinition();
            
            _definition.WateringXp = serverData.WateringXp;
            _definition.FertilizingXp = serverData.FertilizingXp;
            _definition.WateringCooldown = serverData.WateringCooldown;
            _definition.FertilizingCooldown = serverData.FertilizingCooldown;
            
            Debug.Log($"[PlantDataSO] Updated balancing data for: {_definition.Name} from Server.");
        }
    }
}

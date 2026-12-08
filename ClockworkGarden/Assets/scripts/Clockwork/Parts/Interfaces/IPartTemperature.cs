using Assets.scripts.Clockwork.Parts.Status;
using System.Collections.Generic;

namespace Assets.scripts.Clockwork.Parts.Interfaces {
	public interface IPartTemperature {
		Dictionary<StatusType, float> TemperatureModifiers { get; }

		void UpsertTemperatureModifier(StatusType type, float value);
		void RemoveTemperatureModifier(StatusType type);
	}
}

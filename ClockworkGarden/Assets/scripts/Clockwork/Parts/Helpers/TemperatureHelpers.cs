using Assets.scripts.Clockwork.Parts.Interfaces;
using Assets.scripts.Clockwork.Parts.Status;
using Assets.Scripts.Utils;

namespace Assets.scripts.Clockwork.Parts.Helpers {
	public static class TemperatureHelpers {
		public static float GetTemperature(IPartTemperature partTemperature) {
			if (partTemperature.TemperatureModifiers.Count == 0)
				return 0f;

			float temperature = 0f;
			foreach(float modifier in partTemperature.TemperatureModifiers.Values)
				temperature += modifier;

			return temperature / partTemperature.TemperatureModifiers.Count;
		}

		public static void UpdateTemperatureFromModifiers(IPartTemperature partTemperature, BaseStatusController[] statusControls, float addValue = 10f) {
			float temperatureLimit = TemperatureHelpers.GetTemperature(partTemperature);
			if (temperatureLimit == 0)
				return;

			float direction = temperatureLimit > 0 ? 1 : -1;
			foreach (BaseStatusController statusControl in statusControls)
				statusControl.AddWithLimit(StatusType.Temperature, addValue * GameTime.Current * direction, temperatureLimit);
		}
	}
}

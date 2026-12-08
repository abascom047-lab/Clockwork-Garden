using Assets.scripts.Clockwork.Parts.Interfaces;
using Assets.scripts.Clockwork.Parts.Status.Thresholds;
using System;

namespace Assets.scripts.Clockwork.Parts.Status {
	public class ClockStatusController : IncrementalThresholdStatusController {
		private IPartSpeed _partSpeed;
		private IPartTemperature _partTemperature;

		private const int START_THRESHOLD = 10;

		public override void Add(StatusType addType, float addValue) {
			base.Add(addType, addValue);
			CurrentValue = MathF.Max(CurrentValue, 0);
		}

		public override void Set(StatusType setType, float newValue) {
			base.Set(setType, newValue);
			CurrentValue = MathF.Max(CurrentValue, 0);
		}

		protected override void OnStart() {
			_type = StatusType.Clocking;
			_increment = 10;
			_partSpeed = GetComponent<IPartSpeed>();
			_partTemperature = GetComponent<IPartTemperature>();

			CurrentValue = _increment * START_THRESHOLD;
			StartValue = CurrentValue;
			DecaySpeed = 0f;
			_currentThreshold = START_THRESHOLD;

			base.OnStart();
		}

		protected override void ThresholdPassed(int threshold) {
			_partSpeed.UpsertSpeedModifier(_type, 0.1f * threshold);

			if (_partTemperature != null) {
				if (threshold > START_THRESHOLD) {
					_partTemperature.UpsertTemperatureModifier(_type, _increment * threshold);
				} else {
					_partTemperature.RemoveTemperatureModifier(_type);
				}
			}

			base.ThresholdPassed(threshold);
		}
	}
}

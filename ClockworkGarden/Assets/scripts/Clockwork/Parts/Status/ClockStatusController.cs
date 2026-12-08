using Assets.scripts.Clockwork.Parts.Interfaces;
using Assets.scripts.Clockwork.Parts.Status.Thresholds;

namespace Assets.scripts.Clockwork.Parts.Status {
	public class ClockStatusController : IncrementalThresholdStatusController {
		private IPartSpeed _partSpeed;
		private IPartTemperature _partTemperature;

		private const int START_THRESHOLD = 10;

		protected override void OnStart() {
			_type = StatusType.Clocking;
			_increment = 10;
			_partSpeed = GetComponent<IPartSpeed>();
			_partTemperature = GetComponent<IPartTemperature>();

			CurrentValue = START_THRESHOLD * _increment;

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

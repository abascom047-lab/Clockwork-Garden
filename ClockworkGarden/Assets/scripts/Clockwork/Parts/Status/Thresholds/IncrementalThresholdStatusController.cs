using UnityEngine;

namespace Assets.scripts.Clockwork.Parts.Status.Thresholds {
	public class IncrementalThresholdStatusController : BaseStatusController {
		protected float _increment;

		private int _currentThreshold = 0;

		protected override void OnUpdate() {
			if (CurrentValue == _increment)
				return;

			int newThreshold = Mathf.FloorToInt(CurrentValue / _increment);

			if (newThreshold == _currentThreshold)
				return;

			_currentThreshold = newThreshold;
			ThresholdPassed(_currentThreshold);

			base.OnUpdate();
		}

		protected virtual void ThresholdPassed(int threshold) { }
	}
}

namespace Assets.scripts.Clockwork.Parts.Status.Thresholds {
	public class IncrementalThresholdStatusController : BaseStatusController {
		protected float _increment;

		private int _currentThreshold = 0;

		protected override void OnUpdate() {
			if (CurrentValue == _increment)
				return;

			int newThreshold = _currentThreshold;
			int safety = 0;
			if (CurrentValue > _currentThreshold * _increment) {
				while (CurrentValue > newThreshold * _increment) {
					newThreshold++;

					safety++;
					if (safety > 9999)
						break;
				}

				newThreshold--;
			} else {
				while (CurrentValue < newThreshold * _increment) {
					newThreshold--;

					safety++;
					if (safety > 9999)
						break;
				}

				newThreshold++;
			}

			if (newThreshold == _currentThreshold)
				return;

			_currentThreshold = newThreshold;
			ThresholdPassed(_currentThreshold);

			base.OnUpdate();
		}

		protected virtual void ThresholdPassed(int threshold) { }
	}
}

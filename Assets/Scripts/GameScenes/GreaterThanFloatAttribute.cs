using UnityEngine;

namespace UmbraEvolution
{
	public class GreaterThanFloatAttribute : PropertyAttribute
	{
		public float greaterThanFloat;

		public bool inclusive;

		public GreaterThanFloatAttribute(float greaterThanFloat, bool inclusive)
		{
			this.greaterThanFloat = greaterThanFloat;
			this.inclusive = inclusive;
		}
	}
}

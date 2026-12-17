using System;

namespace DanielSteginkUtils.Utilities
{
    /// <summary>
    /// Libray for numeric calculations
    /// </summary>
    public static class Calculations
    {
        /// <summary>
        /// Gets the Silk equivalent of 1 SOUL
        /// </summary>
        /// <returns></returns>
        public static float GetSilkPerSoul()
        {
            // In HK, the default max for SOUL is 99, while the default max for Silk in Silksong is 9
            // Therefore, 1 Silk is roughly equal to 11 SOUL
            float baseSoul = 99f;
            float baseSilk = 9f;
            return baseSilk / baseSoul;
        }

        /// <summary>
        /// Applies a decimal modifier and rounds the result to the nearest int. 
        /// This is intended for getting the "bonus" amount to add to an original amount. 
        /// So, if you want to calculate a 50% bonus to damage, the modifier should be 0.5. 
        /// On the other hand, you want to reduce a value by 10%, the modifier should be -0.1.
        /// </summary>
        /// <param name="baseValue">Base value to multiply</param>
        /// <param name="modifier">Decimal modifier to apply</param>
        /// <param name="roundToZero">If true, allow final value to round to 0</param>
        /// <returns></returns>
        public static int GetBonusInt(int baseValue, float modifier, bool roundToZero = false)
        {
            double moddedValue = modifier * baseValue;

            // If the bonus is 0, return 0
            if (moddedValue == 0)
            {
                return 0;
            }

            // If the bonus is >= 1, return the integer bonus (rounded down)
            double absoluteValue = Math.Abs(moddedValue);
            if (absoluteValue >= 1)
            {
                int floorInt = (int)Math.Floor(absoluteValue);

                // If the modifier is a positive value, the bonus should be positive
                if (modifier >= 0)
                {
                    return floorInt;
                }
                else // Otherwise, the bonus is negative
                {
                    return -floorInt;
                }
            }

            // If the change is less than 1 and 0 is allowed, return 0
            if (roundToZero &&
                absoluteValue < 1)
            {
                return 0;
            }

            // Otherwise, return the integer bonus (rounded up)
            int ceilingInt = (int)Math.Ceiling(absoluteValue);

            // If the modifier is a positive value, the bonus should be positive
            if (modifier >= 0)
            {
                return ceilingInt;
            }
            else // Otherwise, the bonus is negative
            {
                return -ceilingInt;
            }
        }
    }
}
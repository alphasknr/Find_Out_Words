// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("/1NmXLN9xH1XjKLp8AMjVw0VEVtGCAQ7GJaV9S+hOlpQcd7zEF3i5asZmrmrlp2SsR3THWyWmpqanpuYxHMmQ91iG8fdWgyQF8t6LewCQMWlnJhMWSwfkujK8/7S5bxwD9mv5hmalJurGZqRmRmampsv5i7vzKZP2eJtmVR6PIhw8rTDET43e1Hm8jSbzdsNiWBYNy4Jij3APUSmo82YvAUojfWp1pN2KIIk51EOde04yE4m7+K5iENhMnsAEq+fNgA0nmlLrCXl3qqOYfuwUZFFElyWzic7QBnHFQUPM9wrK7CikVXNe+RtNJQ+dzO91Ip00nt0iECPu7qvFOPKTl3GoUgjiS1u8t9o5Hg1Bg53xIHITxic7Sajr5sv1lFvRJmYmpua");
        private static int[] order = new int[] { 13,3,13,9,6,9,11,8,13,9,12,11,12,13,14 };
        private static int key = 155;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}

namespace TBS.Logic
{
    public static class Assertion
    {
        public static void IsNullOrNot(object ob)
        {
            if (ob == null)
            {
                throw new ArgumentNullException();
            }
        }
    }
}

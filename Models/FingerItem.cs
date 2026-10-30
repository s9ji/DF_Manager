namespace DF_Manager.Models
{
    /// <summary>
    /// نموذج تمثيل إصبع اليد للتسجيل على جهاز البصمة
    /// </summary>
    public class FingerItem
    {
        public int Index { get; set; }
        public string Name { get; set; }

        public FingerItem(int index, string name)
        {
            Index = index;
            Name = name;
        }

        public override string ToString() => Name;
    }
}

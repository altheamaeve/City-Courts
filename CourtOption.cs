namespace City_Courts
{
    internal class CourtOption
    {
        public int CourtID { get; set; }

        public string CourtName { get; set; } = string.Empty;

        public override string ToString()
        {
            return CourtName;
        }
    }
}

namespace BookSoft.Domain.Enums
{
    /// <summary>
    /// Typen af autorisastion en behandler har.
    /// Autorisationstypen styrer hvilke behandlinger behandleren må udføre.
    /// </summary>
    public enum AutorisationTypeEnum
    {
        Physiotherapist = 0,  // kan udføre Physiotherapy og Holdtræning
        Sportsmasseuse = 1,        // kan udføre Sportsmassage
        Acupuncturist = 2,    // kan udføre Acupuncture
        Dietician = 3    // kan udføre DietaryGuidance
    }
}

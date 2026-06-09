namespace BookSoft.Domain.Enums
{
    /// <summary>
    /// Alle behandlingstyper BookRight tilbyder.
    /// Hvert enum-værdis name bruges som string nøgle når UI opretter en booking.
    /// Prisen og varighed beregnes fra typen i Appointment-entiteten.
    /// </summary>
    public enum AppointmentTypeEnum
    {
        // Physiotherapy — tre varigheder med stigende price
        Physiotherapy30Min = 0,   // 395 kr
        Physiotherapy45Min = 1,   // 589 kr
        Physiotherapy60Min = 2,   // 745 kr

        // Sportsmassage — to varigheder
        Sportsmassage30Min = 3, // 350 kr
        Sportsmassage60Min = 4, // 699 kr

        // Acupuncture — fast varighed
        Acupuncture45Min = 5,    // 550 kr

        // DietaryGuidance — forskellig price for første og opfølgning
        DietaryGuidance = 6,      // 799 kr, 60 min (første konsultation)
        DietaryGuidanceFollowup = 7,  // 450 kr, 30 min (opfølgning)

        // Holdtræning — price pr. deltager, max 6 deltagere
        GroupExercise60Min = 8   // 150 kr pr. deltager
    }
}

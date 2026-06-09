using BookSoft.Domain.Enums;
using BookSoft.Domain.Exceptions;
using BookSoft.Domain.ValueObjects;

namespace BookSoft.Domain.Entities
{
    public class Practitioner : Person
    {
        public virtual List<Appointment> Appointments { get; private set; } = new();
        public virtual List<Clinic> Clinics { get; private set; } = new();

        public string Specialty { get; protected set; } = null!;

        // autorisationstype styrer hvilke behandlinger behandleren må lave
        public AutorisationTypeEnum AutorisationsType { get; private set; }

        private Practitioner() { } // kræves af ef core

        public Practitioner(string firstName, string middleNames, string lastName,
                            string email, string phoneNumber,
                            string specialty, AutorisationTypeEnum autorisationsType)
            : base(firstName, middleNames, lastName, email, phoneNumber)
        {
            Specialty = specialty;
            AutorisationsType = autorisationsType;
        }

        // tjekker om behandleren er autoriseret til den givne behandlingstype
        public bool KanUdfoereBehandling(AppointmentTypeEnum type) => AutorisationsType switch
        {
            AutorisationTypeEnum.Physiotherapist =>
                type is AppointmentTypeEnum.Physiotherapy30Min
                     or AppointmentTypeEnum.Physiotherapy45Min
                     or AppointmentTypeEnum.Physiotherapy60Min
                     or AppointmentTypeEnum.GroupExercise60Min,

            AutorisationTypeEnum.Sportsmasseuse =>
                type is AppointmentTypeEnum.Sportsmassage30Min
                     or AppointmentTypeEnum.Sportsmassage60Min,

            AutorisationTypeEnum.Acupuncturist =>
                type is AppointmentTypeEnum.Acupuncture45Min,

            AutorisationTypeEnum.Dietician =>
                type is AppointmentTypeEnum.DietaryGuidance
                     or AppointmentTypeEnum.DietaryGuidanceFollowup,

            _ => throw new ArgumentOutOfRangeException(nameof(AutorisationsType))
        };

        public void UpdateDetails(string firstName, string middleNames, string lastName,
                                  string email, string phoneNumber,
                                  string specialty, AutorisationTypeEnum autorisationsType)
        {
            FullName = new FullName(firstName, middleNames, lastName);
            Email = email;
            PhoneNumber = phoneNumber;
            Specialty = specialty;
            AutorisationsType = autorisationsType;
        }
    }
}

using BookSoft.Domain.Enums;
using BookSoft.Domain.Exceptions;

namespace BookSoft.Domain.Entities
{
    public class Appointment : AggregateRoot
    {
        public Guid PatientId { get; private set; }
        public Guid PractitionerId { get; private set; }
        public Guid ClinicId { get; private set; }

        /// <summary>String-repræsentation af AppointmentType — gemt for nem visning i UI.</summary>
        public string AppointmentTypeString { get; private set; } = string.Empty;

        public DateTime AppointmentStartTime { get; private set; }
        public DateTime AppointmentEndTime { get; private set; }
        public bool PaymentStatus { get; private set; }
        public AppointmentStatusEnum AppointmentStatus { get; private set; }
        public AppointmentTypeEnum AppointmentType { get; private set; }

        /// <summary>Endelig price efter bedste rabat er anvendt.</summary>
        public decimal Price { get; private set; }

        /// <summary>
        /// Hvilken rabattype der blev anvendt, f.eks. "Bronze-loyalitet" eller "Fødselsdagsmåned".
        /// Null hvis ingen rabat var relevant.
        /// </summary>
        public string? UsedDiscountType { get; private set; }

        // Navigation properties — loaded by EF when needed
        public virtual Practitioner? Practitioner { get; private set; }
        public virtual Patient? Patient { get; private set; }
        public virtual Clinic? Clinic { get; private set; }

        public void Cancel()
        {
            if (AppointmentStatus == AppointmentStatusEnum.Cancelled)
                throw new DomainException("Aftalen er allerede aflyst.");

            if (AppointmentStatus == AppointmentStatusEnum.Completed)
                throw new DomainException("En afsluttet aftale kan ikke aflyses.");

            AppointmentStatus = AppointmentStatusEnum.Cancelled;
        }

        public void Complete()
        {
            if (AppointmentStatus == AppointmentStatusEnum.Completed)
                throw new DomainException("Aftalen er allerede afsluttet.");

            if (AppointmentStatus == AppointmentStatusEnum.Cancelled)
                throw new DomainException("En aflyst aftale kan ikke afsluttes.");

            AppointmentStatus = AppointmentStatusEnum.Completed;
        }

        private Appointment() { } // krævet af EF Core

        private Appointment(Guid patientId, Guid practitionerId, Guid clinicId,
            string appointmentTypeString, DateTime appointmentStartTime,
            decimal price, string? usedDiscountType)
        {
            PatientId = patientId != Guid.Empty ? patientId : throw new DomainException("PatientId mangler.");
            PractitionerId = practitionerId != Guid.Empty ? practitionerId : throw new DomainException("PractitionerId mangler.");
            ClinicId = clinicId != Guid.Empty ? clinicId : throw new DomainException("ClinicId mangler.");

            AppointmentTypeString = appointmentTypeString;

            // Parse typen først — bruges i varighed-switchen nedenfor
            AppointmentType = Enum.Parse<AppointmentTypeEnum>(AppointmentTypeString, true);

            AppointmentStartTime = appointmentStartTime;
            AppointmentEndTime = appointmentStartTime.AddMinutes(GetDuration(AppointmentType));

            AppointmentStatus = AppointmentStatusEnum.Scheduled;

            Price = price;
            UsedDiscountType = usedDiscountType;

            if (AppointmentStartTime < DateTime.Now)
                throw new DomainException("En aftale kan ikke oprettes i fortiden.");
        }

        /// <summary>
        /// Opretter en ny aftale med den beregnede price og eventuel rabattype.
        /// Kaldes fra CreateNewAppointmentUseCase efter rabatberegning.
        /// </summary>
        public static Appointment CreateNewAppointment(
            Guid patientId, Guid practitionerId, Guid clinicId,
            string appointmentTypeString, DateTime appointmentStartTime,
            decimal price, string? usedDiscountType = null)
        {
            return new Appointment(patientId, practitionerId, clinicId,
                appointmentTypeString, appointmentStartTime, price, usedDiscountType);
        }

        /// <summary>
        /// Returnerer varighed i minutter for den givne behandlingstype.
        /// Static så use casen kan beregne sluttidspunkt til dobbeltbooking-tjek
        /// inden selve aftalen oprettes.
        /// </summary>
        public static int GetDuration(AppointmentTypeEnum type) => type switch
        {
            AppointmentTypeEnum.Physiotherapy30Min              => 30,
            AppointmentTypeEnum.Physiotherapy45Min              => 45,
            AppointmentTypeEnum.Physiotherapy60Min              => 60,
            AppointmentTypeEnum.Sportsmassage30Min              => 30,
            AppointmentTypeEnum.Sportsmassage60Min              => 60,
            AppointmentTypeEnum.Acupuncture45Min                => 45,
            AppointmentTypeEnum.DietaryGuidance                 => 60,
            AppointmentTypeEnum.DietaryGuidanceFollowup         => 30,
            AppointmentTypeEnum.GroupExercise60Min               => 60,
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };

        /// <summary>
        /// Returnerer basisprisen for den givne behandlingstype.
        /// Tillægger 15% aftens-/weekendtillæg automatisk.
        /// Static så use casen kan beregne prisen inden rabatstrategierne køres.
        /// </summary>
        public static decimal GetBasePrice(AppointmentTypeEnum type, DateTime startTime)
        {
            // Grundpris fra prislisten i opgavebeskrivelsen
            decimal basePrice = type switch
            {
                AppointmentTypeEnum.Physiotherapy30Min           => 395m,
                AppointmentTypeEnum.Physiotherapy45Min           => 589m,
                AppointmentTypeEnum.Physiotherapy60Min           => 745m,
                AppointmentTypeEnum.Sportsmassage30Min           => 350m,
                AppointmentTypeEnum.Sportsmassage60Min           => 699m,
                AppointmentTypeEnum.Acupuncture45Min             => 550m,
                AppointmentTypeEnum.DietaryGuidance              => 799m,
                AppointmentTypeEnum.DietaryGuidanceFollowup      => 450m,
                AppointmentTypeEnum.GroupExercise60Min           => 150m, // pr. deltager
                _ => throw new ArgumentOutOfRangeException(nameof(type))
            };

            // 15% tillæg på aften (17:00+) og weekendbookinger
            bool isPast17Bool = startTime.Hour >= 17;
            bool isWeekenedBool = startTime.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday; //man kunne nok have 1 bool til alle 3?

			return isPast17Bool || isWeekenedBool
                ? basePrice * 1.15m
                : basePrice;
        }
    }
}
